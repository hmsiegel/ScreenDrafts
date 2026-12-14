namespace ScreenDrafts.Modules.Audit.Features.Insights.GetActivityInsights;

internal sealed record GetActivityInsightsResponse
{
  public IReadOnlyList<ActivityInsightsDay> Days { get; init; } = [];
  public IReadOnlyList<ActivityInsightsEndpoint> TopEndpoints { get; init; } = [];
  public IReadOnlyList<ActivityInsightsEvent> TopEvents { get; init; } = [];
}
