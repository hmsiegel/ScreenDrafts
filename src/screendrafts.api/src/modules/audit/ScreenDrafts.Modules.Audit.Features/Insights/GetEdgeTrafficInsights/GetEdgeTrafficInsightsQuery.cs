namespace ScreenDrafts.Modules.Audit.Features.Insights.GetEdgeTrafficInsights;

internal sealed record GetEdgeTrafficInsightsQuery(int Days)
  : IQuery<GetEdgeTrafficInsightsResponse>;
