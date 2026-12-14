namespace ScreenDrafts.Modules.Audit.Features.Insights.GetEdgeTrafficInsights;

internal sealed class Endpoint
  : ScreenDraftsEndpoint<InsightsRangeRequest, GetEdgeTrafficInsightsResponse>
{
  public override void Configure()
  {
    Get(AuditRoutes.InsightsTraffic);
    Description(x =>
    {
      x.WithTags(AuditOpenApi.Tag)
        .WithName(AuditOpenApi.Names.Audit_GetEdgeTrafficInsights)
        .Produces<GetEdgeTrafficInsightsResponse>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden);
    });
    Policies(AuditAuth.Permission.AuditRead);
  }

  public override async Task HandleAsync(InsightsRangeRequest req, CancellationToken ct)
  {
    var result = await Sender.Send(new GetEdgeTrafficInsightsQuery(req.Days), ct);

    await this.SendOkAsync(result, ct);
  }
}
