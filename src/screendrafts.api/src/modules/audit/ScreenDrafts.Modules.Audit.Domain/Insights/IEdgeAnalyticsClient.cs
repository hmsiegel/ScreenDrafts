namespace ScreenDrafts.Modules.Audit.Domain.Insights;

public interface IEdgeAnalyticsClient
{
  /// <summary>
  /// Page requests per UTC day, grouped by user agent and response status.
  /// Both bounds are inclusive UTC dates.
  /// </summary>
  Task<Result<IReadOnlyList<EdgeDailyGroup>>> GetDailyGroupsAsync(
    DateTime firstDayUtc,
    DateTime lastDayUtc,
    CancellationToken cancellationToken = default
  );

  /// <summary>Most requested paths over the date range. Both bounds are inclusive UTC dates.</summary>
  Task<Result<IReadOnlyList<EdgePathGroup>>> GetTopPathsAsync(
    DateTime firstDayUtc,
    DateTime lastDayUtc,
    int limit,
    CancellationToken cancellationToken = default
  );
}
