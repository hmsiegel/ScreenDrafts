namespace ScreenDrafts.Modules.Audit.Features.Insights.GetActivityInsights;

internal sealed record ActivityInsightsEndpoint
{
  public string EndpointName { get; init; } = string.Empty;
  public long Requests { get; init; }
  public double P95Ms { get; init; }
  public long ServerErrors { get; init; }
}
