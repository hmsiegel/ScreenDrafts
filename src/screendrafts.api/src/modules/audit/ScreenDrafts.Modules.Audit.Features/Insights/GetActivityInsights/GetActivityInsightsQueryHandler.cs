namespace ScreenDrafts.Modules.Audit.Features.Insights.GetActivityInsights;

internal sealed class GetActivityInsightsQueryHandler(
  IDbConnectionFactory connectionFactory,
  IDateTimeProvider dateTimeProvider
) : IQueryHandler<GetActivityInsightsQuery, GetActivityInsightsResponse>
{
  private const string IntegrationEventSuffix = "IntegrationEvent";

  private readonly IDbConnectionFactory _connectionFactory = connectionFactory;
  private readonly IDateTimeProvider _dateTimeProvider = dateTimeProvider;

  public async Task<Result<GetActivityInsightsResponse>> Handle(
    GetActivityInsightsQuery request,
    CancellationToken cancellationToken
  )
  {
    var days = InsightsRange.Normalize(request.Days);
    var today = _dateTimeProvider.UtcTimeZoneNow.UtcDateTime.Date;
    var firstDay = today.AddDays(-(days - 1));
    var from = new DateTimeOffset(firstDay, TimeSpan.Zero);

    await using var connection = await _connectionFactory.OpenConnectionAsync(cancellationToken);

    // The dashboard's own calls are excluded (route '/audit/insights%') so refreshing it does not inflate the numbers.
    const string dailySql = """
      SELECT
        date_trunc('day', occurred_on_utc AT TIME ZONE 'UTC') AS Day,
        count(DISTINCT actor_id) AS ActiveUsers,
        count(*) FILTER (WHERE actor_id IS NOT NULL) AS Requests,
        count(*) FILTER (WHERE actor_id IS NULL) AS AnonymousRequests
      FROM audit.http_audit_logs
      WHERE occurred_on_utc >= @from
        AND route NOT LIKE '/audit/insights%'
      GROUP BY 1
      ORDER BY 1;
      """;

    const string endpointSql = """
      SELECT
        endpoint_name AS EndpointName,
        count(*) AS Requests,
        COALESCE(percentile_cont(0.95) WITHIN GROUP (ORDER BY duration_ms), 0)::float8 AS P95Ms,
        count(*) FILTER (WHERE status_code >= 500) AS ServerErrors
      FROM audit.http_audit_logs
      WHERE occurred_on_utc >= @from
        AND actor_id IS NOT NULL
        AND route NOT LIKE '/audit/insights%'
      GROUP BY endpoint_name
      ORDER BY 2 DESC
      LIMIT 15;
      """;

    const string eventSql = """
      SELECT
        event_type AS EventType,
        count(*) AS Total
      FROM audit.domain_event_audit_logs
      WHERE occurred_on_utc >= @from
      GROUP BY event_type
      ORDER BY 2 DESC
      LIMIT 20;
      """;

    var dailyRows = (
      await connection.QueryAsync<DailyRow>(
        new CommandDefinition(dailySql, new { from }, cancellationToken: cancellationToken)
      )
    ).ToList();

    var endpointRows = (
      await connection.QueryAsync<EndpointRow>(
        new CommandDefinition(endpointSql, new { from }, cancellationToken: cancellationToken)
      )
    ).ToList();

    var eventRows = (
      await connection.QueryAsync<EventRow>(
        new CommandDefinition(eventSql, new { from }, cancellationToken: cancellationToken)
      )
    ).ToList();

    var byDay = dailyRows.ToDictionary(r => DateOnly.FromDateTime(r.Day));

    var series = Enumerable
      .Range(0, days)
      .Select(i => DateOnly.FromDateTime(firstDay.AddDays(i)))
      .Select(date =>
        byDay.TryGetValue(date, out var row)
          ? new ActivityInsightsDay
          {
            Date = date,
            ActiveUsers = row.ActiveUsers,
            Requests = row.Requests,
            AnonymousRequests = row.AnonymousRequests,
          }
          : new ActivityInsightsDay { Date = date }
      )
      .ToList();

    return new GetActivityInsightsResponse
    {
      Days = series,
      TopEndpoints =
      [
        .. endpointRows.Select(r => new ActivityInsightsEndpoint
        {
          EndpointName = r.EndpointName,
          Requests = r.Requests,
          P95Ms = Math.Round(r.P95Ms, 0),
          ServerErrors = r.ServerErrors,
        }),
      ],
      TopEvents =
      [
        .. eventRows.Select(r => new ActivityInsightsEvent
        {
          EventType = ShortEventName(r.EventType),
          Total = r.Total,
        }),
      ],
    };
  }

  // "ScreenDrafts.Modules.Drafts.IntegrationEvents.DraftCompletedIntegrationEvent" -> "DraftCompleted"
  internal static string ShortEventName(string fullName)
  {
    var name = fullName[(fullName.AsSpan().LastIndexOf('.') + 1)..];

    return
      name.EndsWith(IntegrationEventSuffix, StringComparison.Ordinal)
      && name.Length > IntegrationEventSuffix.Length
      ? name[..^IntegrationEventSuffix.Length]
      : name;
  }

  private sealed record DailyRow(
    DateTime Day,
    long ActiveUsers,
    long Requests,
    long AnonymousRequests
  );

  private sealed record EndpointRow(
    string EndpointName,
    long Requests,
    double P95Ms,
    long ServerErrors
  );

  private sealed record EventRow(string EventType, long Total);
}
