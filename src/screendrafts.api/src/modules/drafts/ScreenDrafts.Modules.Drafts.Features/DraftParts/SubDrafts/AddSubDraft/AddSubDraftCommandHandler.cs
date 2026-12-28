namespace ScreenDrafts.Modules.Drafts.Features.DraftParts.SubDrafts.AddSubDraft;

internal sealed class AddSubDraftCommandHandler(
  IDraftPartRepository draftPartRepository,
  IPublicIdGenerator publicIdGenerator,
  ParticipantResolver participantResolver
) : ICommandHandler<AddSubDraftCommand, string>
{
  private readonly IDraftPartRepository _draftPartRepository = draftPartRepository;
  private readonly IPublicIdGenerator _publicIdGenerator = publicIdGenerator;
  private readonly ParticipantResolver _participantResolver = participantResolver;

  public async Task<Result<string>> Handle(
    AddSubDraftCommand request,
    CancellationToken cancellationToken
  )
  {
    var draftPart = await _draftPartRepository.GetByPublicIdWithSubDraftsAsync(
      request.DraftPartPublicId,
      cancellationToken
    );

    if (draftPart is null)
    {
      return Result.Failure<string>(DraftPartErrors.NotFound(request.DraftPartPublicId));
    }

    var drafters = new List<Participant>();

    foreach (var drafterPublicId in request.DrafterPublicIds ?? [])
    {
      var drafterResult = await _participantResolver.ResolveAsync(
        drafterPublicId,
        ParticipantKind.Drafter,
        cancellationToken
      );

      if (drafterResult.IsFailure)
      {
        return Result.Failure<string>(drafterResult.Errors);
      }

      drafters.Add(drafterResult.Value);
    }

    var subDraftPublicId = _publicIdGenerator.GeneratePublicId(PublicIdPrefixes.SubDraft);

    var result = draftPart.AddSubDraft(
      index: request.Index,
      publicId: subDraftPublicId,
      drafters: drafters
    );

    if (result.IsFailure)
    {
      return Result.Failure<string>(result.Errors);
    }

    _draftPartRepository.Update(draftPart);

    return Result.Success(subDraftPublicId);
  }
}
