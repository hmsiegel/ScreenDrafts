using FastEndpoints;

namespace ScreenDrafts.Modules.Audit.Features.Insights.GetActivityInsights;

internal sealed class Summary : Summary<Endpoint>
{
  public Summary()
  {
    Summary = "Get signed-in activity.";
    Description =
      "Returns active users per day, the busiest signed-in endpoints, and the most frequent integration events.";
    Response<GetActivityInsightsResponse>(StatusCodes.Status200OK);
    Response(StatusCodes.Status401Unauthorized);
    Response(StatusCodes.Status403Forbidden);
  }
}
