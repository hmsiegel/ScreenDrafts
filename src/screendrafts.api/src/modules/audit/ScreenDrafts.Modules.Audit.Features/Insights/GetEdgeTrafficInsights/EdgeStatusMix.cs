namespace ScreenDrafts.Modules.Audit.Features.Insights.GetEdgeTrafficInsights;

internal sealed record EdgeStatusMix
{
  public long Ok2xx { get; init; }
  public long Redirect3xx { get; init; }
  public long ClientError4xx { get; init; }
  public long ServerError5xx { get; init; }
}
