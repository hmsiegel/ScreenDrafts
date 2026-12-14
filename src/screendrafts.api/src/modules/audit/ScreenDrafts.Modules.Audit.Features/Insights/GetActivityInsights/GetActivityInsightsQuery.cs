namespace ScreenDrafts.Modules.Audit.Features.Insights.GetActivityInsights;

internal sealed record GetActivityInsightsQuery(int Days) : IQuery<GetActivityInsightsResponse>;
