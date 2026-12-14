namespace ScreenDrafts.Modules.Audit.Features.Insights.GetActivityInsights;

internal sealed class Endpoint
  : ScreenDraftsEndpoint<InsightsRangeRequest, GetActivityInsightsResponse>
{
  public override void Configure()
  {
    Get(AuditRoutes.InsightsActivity);
    Description(x =>
    {
      x.WithTags(AuditOpenApi.Tag)
        .WithName(AuditOpenApi.Names.Audit_GetActivityInsights)
        .Produces<GetActivityInsightsResponse>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden);
    });
    Policies(AuditAuth.Permission.AuditRead);
  }

  public override async Task HandleAsync(InsightsRangeRequest req, CancellationToken ct)
  {
    var result = await Sender.Send(new GetActivityInsightsQuery(req.Days), ct);

    await this.SendOkAsync(result, ct);
  }
}
