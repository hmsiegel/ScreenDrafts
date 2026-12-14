namespace ScreenDrafts.Modules.Audit.Features.Insights;

/// <summary>
/// Reads Cloudflare edge data through a 10-minute Redis cache, so refreshing the dashboard does not
/// spend Cloudflare's query quota (300 queries per 5 minutes).
/// </summary>
public sealed class EdgeTrafficReader(
  IEdgeAnalyticsClient client,
  ICacheService cache,
  IDateTimeProvider dateTimeProvider
)
{
  private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);

  private readonly IEdgeAnalyticsClient _client = client;
  private readonly ICacheService _cache = cache;
  private readonly IDateTimeProvider _dateTimeProvider = dateTimeProvider;

  /// <summary>Today (UTC) and the <paramref name="days"/> - 1 days before it.</summary>
  internal (DateTime First, DateTime Last) Window(int days)
  {
    var last = _dateTimeProvider.UtcTimeZoneNow.UtcDateTime.Date;
    return (last.AddDays(-(days - 1)), last);
  }

  internal async Task<Result<IReadOnlyList<EdgeDailyGroup>>> GetDailyGroupsAsync(
    int days,
    CancellationToken cancellationToken
  )
  {
    var (first, last) = Window(days);
    var key = $"audit:insights:edge:daily:{first:yyyyMMdd}:{last:yyyyMMdd}";

    var cached = await _cache.GetAsync<List<EdgeDailyGroup>>(key, cancellationToken);
    if (cached is not null)
    {
      return Result.Success<IReadOnlyList<EdgeDailyGroup>>(cached);
    }

    var result = await _client.GetDailyGroupsAsync(first, last, cancellationToken);
    if (result.IsSuccess)
    {
      await _cache.SetAsync(key, result.Value.ToList(), CacheDuration, cancellationToken);
    }

    return result;
  }

  internal async Task<Result<IReadOnlyList<EdgePathGroup>>> GetTopPathsAsync(
    int days,
    int limit,
    CancellationToken cancellationToken
  )
  {
    var (first, last) = Window(days);
    var key = $"audit:insights:edge:paths:{first:yyyyMMdd}:{last:yyyyMMdd}:{limit}";

    var cached = await _cache.GetAsync<List<EdgePathGroup>>(key, cancellationToken);
    if (cached is not null)
    {
      return Result.Success<IReadOnlyList<EdgePathGroup>>(cached);
    }

    var result = await _client.GetTopPathsAsync(first, last, limit, cancellationToken);
    if (result.IsSuccess)
    {
      await _cache.SetAsync(key, result.Value.ToList(), CacheDuration, cancellationToken);
    }

    return result;
  }
}
