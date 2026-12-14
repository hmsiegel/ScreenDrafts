namespace ScreenDrafts.Modules.Audit.Features.Insights.GetSignupInsights;

internal sealed class GetSignupInsightsQueryHandler(
  IDbConnectionFactory connectionFactory,
  IDateTimeProvider dateTimeProvider
) : IQueryHandler<GetSignupInsightsQuery, GetSignupInsightsResponse>
{
  private readonly IDbConnectionFactory _connectionFactory = connectionFactory;
  private readonly IDateTimeProvider _dateTimeProvider = dateTimeProvider;

  public async Task<Result<GetSignupInsightsResponse>> Handle(
    GetSignupInsightsQuery request,
    CancellationToken cancellationToken
  )
  {
    var days = InsightsRange.Normalize(request.Days);
    var today = _dateTimeProvider.UtcTimeZoneNow.UtcDateTime.Date;
    var firstDay = today.AddDays(-(days - 1));
    var from = new DateTimeOffset(firstDay, TimeSpan.Zero);

    await using var connection = await _connectionFactory.OpenConnectionAsync(cancellationToken);

    // Sign-ups come from the Users module's registration event, which covers every path
    // (password, Google, admin-created). Keycloak REGISTER events miss most accounts.
    // Column order must match each row record exactly (Dapper maps records by position and name).
    const string signupSql = """
      SELECT
        date_trunc('day', occurred_on_utc AT TIME ZONE 'UTC') AS Day,
        count(DISTINCT COALESCE(payload->>'userId', payload->>'UserId', id::text)) AS Signups
      FROM audit.domain_event_audit_logs
      WHERE occurred_on_utc >= @from
        AND event_type = 'ScreenDrafts.Modules.Users.IntegrationEvents.UserRegisteredIntegrationEvent'
        AND COALESCE(payload->>'email', payload->>'Email', '') NOT LIKE '%@screendrafts.fake'
      GROUP BY 1
      ORDER BY 1;
      """;

    const string loginSql = """
      SELECT
        date_trunc('day', occurred_on_utc AT TIME ZONE 'UTC') AS Day,
        count(*) FILTER (WHERE event_type = 'LOGIN') AS Logins,
        count(*) FILTER (WHERE event_type = 'LOGIN_ERROR') AS FailedLogins
      FROM audit.auth_audit_logs
      WHERE occurred_on_utc >= @from
        AND event_type IN ('LOGIN', 'LOGIN_ERROR')
        AND COALESCE(details->>'email', '') NOT LIKE '%@screendrafts.fake'
      GROUP BY 1
      ORDER BY 1;
      """;

    var signupRows = (
      await connection.QueryAsync<SignupRow>(
        new CommandDefinition(signupSql, new { from }, cancellationToken: cancellationToken)
      )
    ).ToDictionary(r => DateOnly.FromDateTime(r.Day));

    var loginRows = (
      await connection.QueryAsync<LoginRow>(
        new CommandDefinition(loginSql, new { from }, cancellationToken: cancellationToken)
      )
    ).ToDictionary(r => DateOnly.FromDateTime(r.Day));

    var series = Enumerable
      .Range(0, days)
      .Select(i => DateOnly.FromDateTime(firstDay.AddDays(i)))
      .Select(date => new SignupInsightsDay
      {
        Date = date,
        Signups = signupRows.TryGetValue(date, out var signup) ? signup.Signups : 0,
        Logins = loginRows.TryGetValue(date, out var login) ? login.Logins : 0,
        FailedLogins = loginRows.TryGetValue(date, out var failed) ? failed.FailedLogins : 0,
      })
      .ToList();

    return new GetSignupInsightsResponse
    {
      Days = series,
      TotalSignups = series.Sum(d => d.Signups),
      TotalLogins = series.Sum(d => d.Logins),
      TotalFailedLogins = series.Sum(d => d.FailedLogins),
    };
  }

  private sealed record SignupRow(DateTime Day, long Signups);

  private sealed record LoginRow(DateTime Day, long Logins, long FailedLogins);
}
