namespace ScreenDrafts.Modules.Audit.Features.Insights.GetSignupInsights;

internal sealed record GetSignupInsightsResponse
{
  public IReadOnlyList<SignupInsightsDay> Days { get; init; } = [];
  public long TotalSignups { get; init; }
  public long TotalLogins { get; init; }
  public long TotalFailedLogins { get; init; }
}
