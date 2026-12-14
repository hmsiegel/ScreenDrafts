namespace ScreenDrafts.Modules.Audit.Domain.Insights;

public static class EdgeAnalyticsErrors
{
  public static readonly SDError NotConfigured = SDError.Problem(
    "EdgeAnalytics.NotConfigured",
    "Cloudflare analytics is not configured. Set Audit:Cloudflare ZoneId, ApiToken and Hosts."
  );

  public static SDError RequestFailed(string reason) =>
    SDError.Failure(
      "EdgeAnalytics.RequestFailed",
      $"Cloudflare analytics request failed: {reason}"
    );
}
