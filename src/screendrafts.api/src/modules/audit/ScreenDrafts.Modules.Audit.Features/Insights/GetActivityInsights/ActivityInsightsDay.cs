namespace ScreenDrafts.Modules.Audit.Features.Insights.GetActivityInsights;

internal sealed record ActivityInsightsDay
{
  public DateOnly Date { get; init; }

  /// <summary>Distinct signed-in users who made at least one API call.</summary>
  public long ActiveUsers { get; init; }

  /// <summary>API calls from signed-in users.</summary>
  public long Requests { get; init; }

  /// <summary>API calls with no signed-in user: server-rendered pages, crawlers, public lookups.</summary>
  public long AnonymousRequests { get; init; }
}
