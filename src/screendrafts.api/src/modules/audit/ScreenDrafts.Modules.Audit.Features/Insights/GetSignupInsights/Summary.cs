using FastEndpoints;

namespace ScreenDrafts.Modules.Audit.Features.Insights.GetSignupInsights;

internal sealed class Summary : Summary<Endpoint>
{
  public Summary()
  {
    Summary = "Get sign-up and login counts per day.";
    Description =
      "Counts registrations (from the Users registration event) and logins and failed logins (from Keycloak auth events) per UTC day. Excludes @screendrafts.fake addresses.";
    Response<GetSignupInsightsResponse>(StatusCodes.Status200OK);
    Response(StatusCodes.Status401Unauthorized);
    Response(StatusCodes.Status403Forbidden);
  }
}
