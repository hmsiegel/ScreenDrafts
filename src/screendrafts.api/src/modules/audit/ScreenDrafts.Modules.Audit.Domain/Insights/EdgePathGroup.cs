namespace ScreenDrafts.Modules.Audit.Domain.Insights;

/// <summary>One Cloudflare edge row: page requests for one URL path over a date range.</summary>
public sealed record EdgePathGroup(string Path, long Count);
