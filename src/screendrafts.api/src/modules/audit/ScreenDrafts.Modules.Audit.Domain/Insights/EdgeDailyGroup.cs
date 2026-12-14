namespace ScreenDrafts.Modules.Audit.Domain.Insights;

/// <summary>
/// One Cloudflare edge row: page requests on one UTC day, grouped by user agent and response status.
/// <paramref name="Day"/> is a UTC date at midnight.
/// </summary>
public sealed record EdgeDailyGroup(DateTime Day, string UserAgent, int Status, long Count);
