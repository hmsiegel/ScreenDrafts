namespace ScreenDrafts.Modules.Audit.Features.Insights.GetSignupInsights;

internal sealed record SignupInsightsDay
{
  public DateOnly Date { get; init; }
  public long Signups { get; init; }
  public long Logins { get; init; }
  public long FailedLogins { get; init; }
}
