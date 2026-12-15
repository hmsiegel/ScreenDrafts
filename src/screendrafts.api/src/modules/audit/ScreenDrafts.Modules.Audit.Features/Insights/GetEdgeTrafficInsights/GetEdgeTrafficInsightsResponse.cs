namespace ScreenDrafts.Modules.Audit.Features.Insights.GetEdgeTrafficInsights;

internal sealed record GetEdgeTrafficInsightsResponse
{
  public IReadOnlyList<EdgeTrafficDay> Days { get; init; } = [];
  public EdgeStatusMix StatusMix { get; init; } = new();
  public IReadOnlyList<EdgeTrafficPath> TopPaths { get; init; } = [];
  public IReadOnlyList<EdgeTrafficAgent> TopHumanAgents { get; init; } = [];
  public EdgeProbing Probing { get; init; } = new();
  public long TotalRequests { get; init; }
  public long BotRequests { get; init; }
}
