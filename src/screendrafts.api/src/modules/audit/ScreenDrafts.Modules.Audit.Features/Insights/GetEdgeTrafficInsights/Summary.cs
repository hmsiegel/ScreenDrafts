using FastEndpoints;

namespace ScreenDrafts.Modules.Audit.Features.Insights.GetEdgeTrafficInsights;

internal sealed class Summary : Summary<Endpoint>
{
  public Summary()
  {
    Summary = "Get page traffic from the Cloudflare edge.";
    Description =
      "Returns page requests per day split into likely human and bot, the status mix, and the most requested paths. Counts are sampled estimates.";
    Response<GetEdgeTrafficInsightsResponse>(StatusCodes.Status200OK);
    Response(StatusCodes.Status401Unauthorized);
    Response(StatusCodes.Status403Forbidden);
  }
}
