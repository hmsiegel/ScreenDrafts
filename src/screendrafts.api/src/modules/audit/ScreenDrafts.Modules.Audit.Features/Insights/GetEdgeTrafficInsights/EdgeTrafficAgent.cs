namespace ScreenDrafts.Modules.Audit.Features.Insights.GetEdgeTrafficInsights;

internal sealed record EdgeTrafficAgent
{
  public string UserAgent { get; init; } = string.Empty;
  public long Requests { get; init; }
  public long Refused { get; init; }
}
