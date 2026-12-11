namespace ScreenDrafts.Modules.Drafts.Features.DraftParts.DraftPositions.SetDraftPosition;

internal sealed class SetDraftPositionsCommandHandler(
  IDraftPartRepository draftPartRepository,
  IPublicIdGenerator publicIdGenerator
) : ICommandHandler<SetDraftPositionsCommand>
{
  private readonly IDraftPartRepository _draftPartRepository = draftPartRepository;
  private readonly IPublicIdGenerator _publicIdGenerator = publicIdGenerator;

  public async Task<Result> Handle(
    SetDraftPositionsCommand request,
    CancellationToken cancellationToken
  )
  {
    var draftPart = await _draftPartRepository.GetByPublicIdAsync(
      request.DraftPartId,
      cancellationToken
    );

    if (draftPart is null)
    {
      return Result.Failure(DraftPartErrors.NotFound(request.DraftPartId));
    }

    if (draftPart.GameBoard is null)
    {
      return Result.Failure(DraftPartErrors.GameBoardNotFound);
    }

    var gameBoard = draftPart.GameBoard;

    List<DraftPosition> draftPositions = [];

    foreach (var position in request.Positions)
    {
      var publicId = _publicIdGenerator.GeneratePublicId(PublicIdPrefixes.DraftPosition);

      var draftPosition = DraftPosition.Create(
        gameBoard: gameBoard,
        name: position.Name,
        picks: position.Picks,
        publicId: publicId,
        hasBonusVeto: position.HasBonusVeto,
        hasBonusVetoOverride: position.HasBonusVetoOverride,
        hasBonusFungibleToken: position.HasBonusFungibleToken
      );

      if (draftPosition.IsFailure)
      {
        return Result.Failure(draftPosition.Errors);
      }

      draftPositions.Add(draftPosition.Value);
    }

    var validation = gameBoard.ValidateDraftPositions(draftPositions);

    if (validation.IsFailure)
    {
      return validation;
    }

    var revokeResult = draftPart.RevokeAwardsForAssignedPositions();

    if (revokeResult.IsFailure)
    {
      return revokeResult;
    }

    gameBoard.ClearPositions();

    var assignResult = gameBoard.AssignDraftPositions(draftPositions);

    if (assignResult.IsFailure)
    {
      return assignResult;
    }

    var communityPosResult = draftPart.EnsureCommunityPositions(() =>
      _publicIdGenerator.GeneratePublicId(PublicIdPrefixes.DraftPosition)
    );

    if (communityPosResult.IsFailure)
    {
      return Result.Failure(communityPosResult.Errors);
    }

    _draftPartRepository.Update(draftPart);
    return Result.Success();
  }
}
