namespace ScreenDrafts.Modules.Audit.Features.Insights.GetActivityInsights;

internal sealed record ActivityInsightsEvent
{
  public string EventType { get; init; } = string.Empty;
  public long Total { get; init; }
}
