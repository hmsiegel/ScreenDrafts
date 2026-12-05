namespace ScreenDrafts.Modules.Drafts.Domain.DraftParts.Errors;

public static class DraftPartErrors
{
  public static readonly SDError DraftNotStarted = SDError.Conflict(
    code: "DraftPart.DraftNotStarted",
    description: "Draft part has not started."
  );

  public static readonly SDError CommunityPicksNotAllowed = SDError.Conflict(
    code: "DraftPart.CommunityPicksNotAllowed",
    description: "Community picks are not allowed."
  );

  public static readonly SDError CommunityPicksExceeded = SDError.Conflict(
    code: "DraftPart.CommunityPicksExceeded",
    description: "Community picks exceeded the allowed limit."
  );

  public static readonly SDError NoRemainingVetoes = SDError.Conflict(
    code: "DraftPart.NoRemainingVetoes",
    description: "No remaining vetoes available."
  );

  public static readonly SDError VetoOverridesNotAllowed = SDError.Conflict(
    code: "DraftPart.VetoOverridesNotAllowed",
    description: "Veto overrides are not allowed."
  );

  public static readonly SDError VetoOverridesNotAllowedInSpeedDrafts = SDError.Conflict(
    code: "DraftPart.VetoOverridesNotAllowedInSpeedDraftsOrStandardDrafts",
    description: "Veto overrides are not allowed in speed drafts or standard drafts."
  );

  public static readonly SDError NoRemainingVetoOverrides = SDError.Conflict(
    code: "DraftPart.NoRemainingVetoOverrides",
    description: "No remaining veto overrides available."
  );

  public static readonly SDError PartIndexIsOutOfRange = SDError.Conflict(
    code: "DraftPart.PartIndexIsOutOfRange",
    description: "Part index is out of range."
  );

  public static readonly SDError CannotChangePartIndexAfterDraftHasStarted = SDError.Conflict(
    code: "DraftPart.CannotChangePartIndexAfterDraftHasStarted",
    description: "Cannot change part index after draft has started."
  );

  public static readonly SDError DraftCanOnlyBeStartedIfItIsCreated = SDError.Conflict(
    code: "DraftPart.DraftCanOnlyBeStartedIfItIsCreated",
    description: "Draft can only be started if it is created."
  );

  public static readonly SDError CannotStartDraftWithoutAllParticipants = SDError.Conflict(
    code: "DraftPart.CannotStartDraftWithoutAllParticipants",
    description: "Cannot start draft without all participants."
  );

  public static readonly SDError CannotStartDraftWithoutAllHosts = SDError.Conflict(
    code: "DraftPart.CannotStartDraftWithoutAllHosts",
    description: "Cannot start draft without all hosts."
  );

  public static readonly SDError CannotStartADraftWithoutAtLeastTwoParticipants = SDError.Conflict(
    code: "DraftPart.CannotStartADraftWithoutAtLeastTwoParticipants",
    description: "Cannot start a draft without at least two participants."
  );

  public static readonly SDError MinimumPositionMustBeGreaterThanZero = SDError.Conflict(
    code: "DraftPart.MinimumPositionMustBeGreaterThanZero",
    description: "Minimum position must be greater than zero."
  );

  public static readonly SDError MaxPositionIsOutOfRange = SDError.Conflict(
    code: "DraftPart.MaxPositionIsOutOfRange",
    description: "Maximum position is out of range."
  );

  public static readonly SDError ParticpantPublicIdRequired = SDError.Failure(
    code: "DraftPart.ParticpantPublicIdRequired",
    description: "Participant public ID is required."
  );

  public static readonly SDError InvalidParticipantKind = SDError.Failure(
    code: "DraftPart.InvalidParticipantKind",
    description: "Invalid participant kind."
  );

  public static readonly SDError InvalidPublicId = SDError.Failure(
    code: "DraftPart.InvalidPublicId",
    description: "Invalid public ID."
  );

  public static readonly SDError GameBoardNotFound = SDError.NotFound(
    code: "DraftPart.GameBoardNotFound",
    description: "Game board not found."
  );

  public static readonly SDError InvalidStatusForScheduling = SDError.Conflict(
    code: "DraftPart.InvalidStatusForScheduling",
    description: "Draft part can only be scheduled while Created or Paused."
  );

  public static readonly SDError InvalidStatusForTriviaAssignment = SDError.Conflict(
    code: "DraftPart.InvalidStatusForTriviaAssignment",
    description: "Invalid status for trivia assignment."
  );

  public static readonly SDError MaxCommunityPicksCannotBeNegative = SDError.Conflict(
    code: "DraftPart.MaxCommunityPicksCannotBeNegative",
    description: "Maximum community picks cannot be negative."
  );

  public static readonly SDError MaxCommunityVetoesCannotBeNegative = SDError.Conflict(
    code: "DraftPart.MaxCommunityVetoesCannotBeNegative",
    description: "Maximum community vetoes cannot be negative."
  );

  public static readonly SDError InvalidZoomSessionName = SDError.Conflict(
    code: "DraftPart.InvalidZoomSessionName",
    description: "Invalid Zoom session name."
  );

  public static readonly SDError ZoomSessionAlreadyActive = SDError.Conflict(
    code: "DraftPart.ZoomSessionAlreadyActive",
    description: "Zoom session is already active."
  );

  public static readonly SDError NoActiveZoomSession = SDError.Conflict(
    code: "DraftPart.NoActiveZoomSession",
    description: "No active Zoom session."
  );

  public static readonly SDError OnlyPrimaryHostCanRevealPicks = SDError.Conflict(
    code: "DraftPart.OnlyPrimaryHostCanRevealPicks",
    description: "Only the primary host can reveal picks."
  );

  public static readonly SDError VetoNotOnMostRecentPick = SDError.Conflict(
    code: "DraftPart.VetoNotOnMostRecentPick",
    description: "Veto can only be applied to the most recent pick."
  );

  public static readonly SDError CannotOverrideOwnPick = SDError.Conflict(
    code: "DraftPart.CannotOverrideOwnPick",
    description: "A participant cannot use a veto override to save their own pick."
  );

  public static readonly SDError OnlyAssignedDrafterCanPlayBoostersPick = SDError.Conflict(
    code: "DraftPart.OnlyAssignedDrafterCanPlayBoostersPick",
    description: "Only the assigned drafter can play the booster pick."
  );

  public static readonly SDError OnlyBoostersChampionCanPlayThisFilm = SDError.Conflict(
    code: "DraftPart.OnlyBoostersChampionCanPlayThisFilm",
    description: "Only the Booster's Champion can play this film."
  );

  public static readonly SDError OnlyDesignatedRecipientCanRevealPick = SDError.Conflict(
    code: "DraftPart.OnlyDesignatedRecipientCanRevealPick",
    description: "Only the designated recipient can reveal the pick."
  );

  public static SDError NotFound(Guid draftPartId) =>
    SDError.NotFound(
      code: "DraftPart.NotFound",
      description: $"Draft part with ID '{draftPartId}' is not found."
    );

  public static SDError NotFound(string draftPartId) =>
    SDError.NotFound(
      code: "DraftPart.NotFound",
      description: $"Draft part with ID '{draftPartId}' is not found."
    );

  public static SDError ParticipantAlreadyAdded(Guid participantId) =>
    SDError.Conflict(
      code: "DraftPart.ParticipantAlreadyAdded",
      description: $"Participant with ID '{participantId}' is already added to the draft part."
    );

  public static SDError ParticipantNotFound(Guid participantId) =>
    SDError.NotFound(
      code: "DraftPart.ParticipantNotFound",
      description: $"Participant with ID '{participantId}' is not found in the draft part."
    );

  public static SDError PickPositionAlreadyExists(int position) =>
    SDError.Conflict(
      code: "DraftPart.PickPositionAlreadyExists",
      description: $"Pick position '{position}' already exists."
    );

  public static SDError InvalidPickPlayOrder(int playOrder) =>
    SDError.Conflict(
      code: "DraftPart.InvalidPickPlayOrder",
      description: $"Invalid pick play order '{playOrder}'."
    );

  public static SDError MovieAlreadyPickedInThisDraft(string movieTitle) =>
    SDError.Conflict(
      code: "DraftPart.MovieAlreadyPickedInThisDraft",
      description: $"'{movieTitle}' has already been picked in this draft."
    );

  public static SDError PickNotFound(Guid pickId) =>
    SDError.NotFound(
      code: "DraftPart.PickNotFound",
      description: $"Pick with ID '{pickId}' is not found."
    );

  public static SDError PickNotFound(int playOrder) =>
    SDError.NotFound(
      code: "DraftPart.PickNotFound",
      description: $"Pick with playOrder '{playOrder}' is not found."
    );

  public static SDError VetoNotFound(Guid value) =>
    SDError.NotFound(
      code: "DraftPart.VetoNotFound",
      description: $"Veto with ID '{value}' is not found."
    );

  public static SDError VetoNotFound(int playOrder) =>
    SDError.NotFound(
      code: "DraftPart.VetoNotFound",
      description: $"Veto with play order '{playOrder}' is not found."
    );

  public static SDError ParticipantDoesNotBelongToThisDraftPart(Participant playedBy) =>
    SDError.Conflict(
      code: "DraftPart.ParticipantDoesNotBelongToThisDraftPart",
      description: $"Participant with ID '{playedBy}' does not belong to this draft part."
    );

  public static SDError ParticipantAlreadyHasTriviaResult(Participant participantId) =>
    SDError.Conflict(
      code: "DraftPart.ParticipantAlreadyHasTriviaResult",
      description: $"Participant with ID '{participantId}' already has a trivia result."
    );

  public static SDError SubDraftIndexAlreadyExists(int index) =>
    SDError.Conflict(
      code: "DraftPart.SubDraftIndexAlreadyExists",
      description: $"Sub draft with index '{index}' already exists."
    );

  public static readonly SDError OnlyDraftersCanBePhantoms = SDError.Conflict(
    code: "DraftPart.OnlyDraftersCanBePhantoms",
    description: "Only drafters can be marked as phantom drafters."
  );

  public static readonly SDError PhantomCannotBeClearedAfterStart = SDError.Conflict(
    code: "DraftPart.PhantomCannotBeClearedAfterStart",
    description: "A phantom mark can only be cleared before the draft part starts."
  );

  public static readonly SDError PhantomCannotWinTrivia = SDError.Conflict(
    code: "DraftPart.PhantomCannotWinTrivia",
    description: "A phantom drafter does not take part in trivia."
  );

  public static readonly SDError PhantomCannotHoldPosition = SDError.Conflict(
    code: "DraftPart.PhantomCannotHoldPosition",
    description: "A phantom drafter cannot be assigned a draft position."
  );

  public static readonly SDError PhantomCannotPlayPicks = SDError.Conflict(
    code: "DraftPart.PhantomCannotPlayPicks",
    description: "A phantom drafter does not make picks."
  );
}
