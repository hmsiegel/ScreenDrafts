namespace ScreenDrafts.Modules.Audit.Features.Insights.GetSignupInsights;

internal sealed class Endpoint
  : ScreenDraftsEndpoint<InsightsRangeRequest, GetSignupInsightsResponse>
{
  public override void Configure()
  {
    Get(AuditRoutes.InsightsSignups);
    Description(x =>
    {
      x.WithTags(AuditOpenApi.Tag)
        .WithName(AuditOpenApi.Names.Audit_GetSignupInsights)
        .Produces<GetSignupInsightsResponse>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden);
    });
    Policies(AuditAuth.Permission.AuditRead);
  }

  public override async Task HandleAsync(InsightsRangeRequest req, CancellationToken ct)
  {
    var result = await Sender.Send(new GetSignupInsightsQuery(req.Days), ct);

    await this.SendOkAsync(result, ct);
  }
}
