namespace ScreenDrafts.Modules.Drafts.Features.Drafts.ClearCampaign;

internal sealed class Endpoint : ScreenDraftsEndpointWithoutRequest
{
  public override void Configure()
  {
    Delete(DraftRoutes.Campaign);
    Description(x =>
    {
      x.WithDescription("Removes a campaign from a draft.")
        .WithTags(DraftsOpenApi.Tags.Campaigns)
        .WithName(DraftsOpenApi.Names.Drafts_RemoveCampaign)
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized);
    });
    Policies(DraftsAuth.Permissions.DraftUpdate);
  }

  public override async Task HandleAsync(CancellationToken ct)
  {
    var publicId = Route<string>("publicId");

    if (string.IsNullOrWhiteSpace(publicId))
    {
      await Send.ErrorsAsync(StatusCodes.Status400BadRequest, ct);
      return;
    }

    var command = new ClearCampaignDraftCommand { DraftId = publicId };

    var result = await Sender.Send(request: command, cancellationToken: ct);

    await this.SendNoContentAsync(result, ct);
  }
}
