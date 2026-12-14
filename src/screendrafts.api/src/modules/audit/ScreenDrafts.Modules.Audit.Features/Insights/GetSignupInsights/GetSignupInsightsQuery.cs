namespace ScreenDrafts.Modules.Audit.Features.Insights.GetSignupInsights;

internal sealed record GetSignupInsightsQuery(int Days) : IQuery<GetSignupInsightsResponse>;
