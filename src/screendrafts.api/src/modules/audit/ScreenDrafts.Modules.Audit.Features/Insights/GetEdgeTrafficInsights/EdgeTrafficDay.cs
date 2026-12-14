namespace ScreenDrafts.Modules.Audit.Features.Insights.GetEdgeTrafficInsights;

internal sealed record EdgeTrafficDay
{
  public DateOnly Date { get; init; }
  public long Total { get; init; }
  public long Bots { get; init; }
  public long LikelyHuman { get; init; }
}
