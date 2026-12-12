namespace ScreenDrafts.Modules.Drafts.Features.Campaigns.Edit;

internal sealed class EditCampaignCommandHandler(ICampaignRepository campaignRepository)
  : ICommandHandler<EditCampaignCommand>
{
  private readonly ICampaignRepository _campaignRepository = campaignRepository;

  public async Task<Result> Handle(EditCampaignCommand request, CancellationToken cancellationToken)
  {
    var campaign = await _campaignRepository.GetByPublicIdAsync(
      request.PublicId,
      cancellationToken
    );

    if (campaign is null)
    {
      return Result.Failure(CampaignErrors.NotFound(request.PublicId));
    }

    if (request.Name is not null)
    {
      var renameResult = campaign.Rename(request.Name);
      if (renameResult.IsFailure)
      {
        return renameResult;
      }
    }

    if (request.Slug is not null)
    {
      var changeSlugResult = campaign.ChangeSlug(request.Slug);
      if (changeSlugResult.IsFailure)
      {
        return changeSlugResult;
      }
    }

    if (request.Description is not null)
    {
      var changeDescriptionResult = campaign.ChangeDescription(request.Description);
      if (changeDescriptionResult.IsFailure)
      {
        return changeDescriptionResult;
      }
    }

    _campaignRepository.Update(campaign);

    return Result.Success();
  }
}
