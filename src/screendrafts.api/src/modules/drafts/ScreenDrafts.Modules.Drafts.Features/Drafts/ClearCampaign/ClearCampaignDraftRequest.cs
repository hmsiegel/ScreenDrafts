namespace ScreenDrafts.Modules.Drafts.Features.Drafts.ClearCampaign;

internal sealed record ClearCampaignDraftRequest
{
  [FromRoute(Name = "publicId")]
  public required string DraftId { get; init; }
}
