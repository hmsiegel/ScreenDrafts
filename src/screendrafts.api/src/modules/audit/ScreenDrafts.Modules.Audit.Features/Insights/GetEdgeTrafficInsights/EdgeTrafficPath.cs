namespace ScreenDrafts.Modules.Audit.Features.Insights.GetEdgeTrafficInsights;

internal sealed record EdgeTrafficPath
{
  public string Path { get; init; } = string.Empty;
  public long Requests { get; init; }
}
