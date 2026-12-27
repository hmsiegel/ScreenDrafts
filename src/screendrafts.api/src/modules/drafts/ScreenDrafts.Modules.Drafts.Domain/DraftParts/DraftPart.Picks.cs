namespace ScreenDrafts.Modules.Drafts.Domain.DraftParts;

public sealed partial class DraftPart
{
  public Result<PickId> PlayPick(
    Movie movie,
    int draftPosition,
    int playOrder,
    Participant participantId,
    int canonicalPolicyValue,
    SubDraftId? subDraftId = null,
    string? movieVersionName = null,
    string? actedByPublicId = null,
    Func<Guid, bool>? isMovieAlreadyPickedInWholeDraft = null,
    IReadOnlyList<Guid>? teamDrafterIdValues = null,
    Participant? explicitRevealRecipient = null
  )
  {
    ArgumentNullException.ThrowIfNull(movie);

    if (Status != DraftPartStatus.InProgress)
    {
      return Result.Failure<PickId>(DraftPartErrors.DraftNotStarted);
    }

    if (participantId.Kind == ParticipantKind.Community)
    {
      var budget = ResolvePartBudget(DraftType);

      if (budget.MaxCommunityPicks <= 0)
      {
        return Result.Failure<PickId>(DraftPartErrors.CommunityPicksNotAllowed);
      }

      if (CommunityPicksUsed >= budget.MaxCommunityPicks)
      {
        return Result.Failure<PickId>(DraftPartErrors.CommunityPicksExceeded);
      }
    }

    if (IsMovieAlreadyPickedInThisPart(movie.Id, subDraftId))
    {
      return Result.Failure<PickId>(
        DraftPartErrors.MovieAlreadyPickedInThisDraft(movie.MovieTitle)
      );
    }

    if (isMovieAlreadyPickedInWholeDraft is not null && isMovieAlreadyPickedInWholeDraft(movie.Id))
    {
      return Result.Failure<PickId>(
        DraftPartErrors.MovieAlreadyPickedInThisDraft(movie.MovieTitle)
      );
    }

    string? effectiveVersionName = movieVersionName;

    if (TryGetRequiredMovieVersion(movie.Id, out var required))
    {
      if (
        string.IsNullOrWhiteSpace(movieVersionName)
        || !movieVersionName.Trim().Equals(required, StringComparison.OrdinalIgnoreCase)
      )
      {
        return Result.Failure<PickId>(MovieErrors.VersionDoesNotMatchRequiredPolicy);
      }

      effectiveVersionName = required;
    }

    // Booster's Champion pick — checked before any mutation, same as the other early
    // guards below. Purely a (film, drafter) reservation, independent of board position —
    // the champion can play it wherever they choose, but nobody else can play THIS film at
    // all. See BoostersChampionAssignment's remarks for why this isn't tied to DraftPosition.
    if (movie.TmdbId.HasValue)
    {
      var boostersAssignment = _boostersChampionAssignments.FirstOrDefault(a =>
        a.TmdbId == movie.TmdbId.Value
      );

      if (
        boostersAssignment is not null
        && (
          participantId.Kind != ParticipantKind.Drafter
          || participantId.Value != boostersAssignment.AssignedDrafterIdValue
        )
      )
      {
        return Result.Failure<PickId>(DraftPartErrors.OnlyBoostersChampionCanPlayThisFilm);
      }
    }

    var draftPartParticipant = _draftPartParticipants.FirstOrDefault(p =>
      p.ParticipantId == participantId
    );

    if (draftPartParticipant is null)
    {
      return Result.Failure<PickId>(DraftPartErrors.ParticipantNotFound(participantId.Value));
    }

    if (draftPartParticipant.IsPhantom)
    {
      return Result.Failure<PickId>(DraftPartErrors.PhantomCannotPlayPicks);
    }

    if (!IsInSubDraft(participantId, subDraftId))
    {
      return Result.Failure<PickId>(SubDraftErrors.ParticipantNotInSubDraft);
    }

    var pickResult = Pick.Create(
      position: draftPosition,
      movie: movie,
      playedByParticipant: draftPartParticipant,
      draftPart: this,
      movieVersionName: effectiveVersionName,
      playOrder: playOrder,
      subDraftId: subDraftId,
      actedByPublicId: actedByPublicId
    );

    if (pickResult.IsFailure)
    {
      return Result.Failure<PickId>(pickResult.Errors);
    }

    var pick = pickResult.Value;

    var addResult = AddPickInternal(pick, subDraftId);

    if (addResult.IsFailure)
    {
      return Result.Failure<PickId>(addResult.Errors);
    }

    if (participantId.Kind == ParticipantKind.Team)
    {
      pick.SetTeamPickCredits(teamDrafterIdValues);
    }

    if (
      IsHostless
      && DraftType != DraftType.SpeedDraft
      && participantId.Kind != ParticipantKind.Community
    )
    {
      var recipientParticipant = explicitRevealRecipient;

      if (recipientParticipant is null)
      {
        var otherDrafters = _draftPartParticipants
          .Where(p => !p.IsPhantom)
          .Select(p => p.ParticipantId)
          .Where(p => p != participantId && p.Kind == ParticipantKind.Drafter)
          .ToList();

        if (otherDrafters.Count == 1)
        {
          recipientParticipant = otherDrafters[0];
        }
      }

      if (recipientParticipant is not null)
      {
        var recipientDraftPartParticipant = _draftPartParticipants.FirstOrDefault(p =>
          p.ParticipantId == recipientParticipant.Value
        );

        if (recipientDraftPartParticipant is not null)
        {
          pick.SetRevealAuthorizedParticipant(recipientDraftPartParticipant);
        }
      }
    }

    if (DraftType == DraftType.SpeedDraft || participantId.Kind == ParticipantKind.Community)
    {
      var revealResult = pick.RevealPick(actedByPublicId);

      if (revealResult.IsFailure)
      {
        return Result.Failure<PickId>(revealResult.Errors);
      }
    }

    if (participantId.Kind == ParticipantKind.Community)
    {
      IncrementCommunityPicksUsed();
    }

    Raise(
      new PickAddedDomainEvent(
        draftPartId: Id.Value,
        draftPartPublicId: PublicId,
        pickId: pick.Id.Value,
        playOrder: playOrder,
        imdbId: movie.ImdbId,
        tmdbId: movie.TmdbId,
        movieTitle: movie.MovieTitle,
        boardPosition: draftPosition,
        moviePublicId: movie.PublicId,
        participantId: participantId.Value,
        participantKind: participantId.Kind.Value,
        draftId: DraftId.Value,
        draftPublicId: DraftPublicId,
        canonicalPolicyValue: canonicalPolicyValue,
        subDraftId: subDraftId?.Value,
        subDraftPublicId: ResolveSubDraftPublicId(subDraftId)
      )
    );

    return Result.Success(pick.Id);
  }

  public Result UndoPick(int playOrder, SubDraftId? subDraftId = null)
  {
    var pick = _picks.FirstOrDefault(p => p.PlayOrder == playOrder && p.SubDraftId == subDraftId);

    if (pick is null)
    {
      return Result.Success();
    }

    _picks.Remove(pick);

    Raise(
      new PickUndoDomainEvent(
        draftPartId: Id.Value,
        draftPartPublicId: PublicId,
        playOrder: playOrder,
        boardPosition: pick.Position,
        tmdbId: pick.Movie.TmdbId ?? 0,
        movieTitle: pick.Movie.MovieTitle,
        draftId: DraftId.Value,
        draftPublicId: DraftPublicId,
        moviePublicId: pick.Movie.PublicId,
        playedByParticipantId: pick.PlayedByParticipantIdValue,
        playedByParticipantKind: pick.PlayedByParticipantKindValue.Value,
        subDraftId: pick.SubDraftId?.Value,
        subDraftPublicId: ResolveSubDraftPublicId(pick.SubDraftId)
      )
    );

    UpdatedAtUtc = DateTime.UtcNow;

    return Result.Success();
  }

  public Result RevealPick(int playOrder, string? actedByPublicId, int canonicalPolicyValue)
  {
    if (Status != DraftPartStatus.InProgress)
    {
      return Result.Failure(DraftPartErrors.DraftNotStarted);
    }

    var pick = _picks.SingleOrDefault(p => p.PlayOrder == playOrder);

    if (pick is null)
    {
      return Result.Failure(DraftPartErrors.PickNotFound(playOrder));
    }

    var result = pick.RevealPick(actedByPublicId);

    var autoVetoResult = TryApplyAutoVeto(pick);

    if (autoVetoResult.IsFailure)
    {
      return Result.Failure<PickId>(autoVetoResult.Errors);
    }

    if (result.IsFailure)
    {
      return Result.Failure(result.Errors);
    }

    Raise(
      new PickRevealedDomainEvent(
        draftPartId: Id.Value,
        draftPartPublicId: PublicId,
        pickId: pick.Id.Value,
        playOrder: playOrder,
        movieId: pick.MovieId,
        actedByPublicId: actedByPublicId,
        draftId: DraftId.Value,
        draftPublicId: DraftPublicId,
        canonicalPolicyValue: canonicalPolicyValue,
        subDraftId: pick.SubDraftId?.Value,
        subDraftPublicId: ResolveSubDraftPublicId(pick.SubDraftId)
      )
    );

    return Result.Success();
  }

  public Result ApplyVeto(
    PickId pickId,
    Participant issuerId,
    string? actedByPublicId = null,
    string? fungibleTokenName = null
  )
  {
    ArgumentNullException.ThrowIfNull(pickId);

    var pick = _picks.FirstOrDefault(p => p.Id.Value == pickId.Value);

    if (pick is null)
    {
      return Result.Failure(DraftPartErrors.PickNotFound(pickId.Value));
    }

    // ── Veto scope guard ──────────────────────────────────────────────────────
    // A veto may only be applied to the most recently played pick.
    // A pick is "most recent" by play order regardless of veto state —
    // only the last play attempt is eligible.
    var maxPlayOrder = _picks.Where(p => p.SubDraftId == pick.SubDraftId).Max(p => p.PlayOrder);

    if (pick.PlayOrder != maxPlayOrder)
    {
      return Result.Failure(DraftPartErrors.VetoNotOnMostRecentPick);
    }
    // ─────────────────────────────────────────────────────────────────────────

    if (Status != DraftPartStatus.InProgress)
    {
      return Result.Failure(DraftPartErrors.DraftNotStarted);
    }

    if (!IsInSubDraft(issuerId, pick.SubDraftId))
    {
      return Result.Failure(SubDraftErrors.ParticipantNotInSubDraft);
    }

    var participant = GetParticipantRequired(issuerId);
    var spentFromFungiblePool = false;

    if (issuerId.Kind != ParticipantKind.Community)
    {
      if (!participant.CanUseVeto())
      {
        return Result.Failure(DraftPartErrors.NoRemainingVetoes);
      }

      spentFromFungiblePool = participant.SpendVeto();
    }

    var vetoResult = Veto.Create(
      pick: pick,
      issuedByParticipant: participant,
      actedByPublicId: actedByPublicId,
      note: spentFromFungiblePool ? fungibleTokenName : null,
      spentFromFungiblePool: spentFromFungiblePool
    );

    if (vetoResult.IsFailure)
    {
      if (issuerId.Kind != ParticipantKind.Community)
      {
        participant.RefundVeto(spentFromFungiblePool);
      }

      return Result.Failure(vetoResult.Errors);
    }

    var veto = vetoResult.Value;

    var apply = pick.ApplyVeto(veto);

    if (apply.IsFailure)
    {
      if (issuerId.Kind != ParticipantKind.Community)
      {
        participant.RefundVeto(spentFromFungiblePool);
      }
      return apply;
    }

    Raise(
      new VetoAddedDomainEvent(
        draftPartId: Id.Value,
        draftPartPublicId: PublicId,
        tmdbId: pick.Movie.TmdbId,
        participantId: participant.ParticipantIdValue,
        participantKind: participant.ParticipantKindValue.Value,
        draftId: DraftId.Value,
        draftPublicId: DraftPublicId,
        playOrder: pick.PlayOrder,
        movieTitle: pick.Movie?.MovieTitle,
        playedByParticipantId: pick.PlayedByParticipant.ParticipantIdValue,
        playedByParticipantKind: pick.PlayedByParticipant.ParticipantKindValue.Value,
        moviePublicId: pick.Movie!.PublicId,
        boardPosition: pick.Position,
        subDraftId: pick.SubDraftId?.Value,
        subDraftPublicId: ResolveSubDraftPublicId(pick.SubDraftId)
      )
    );
    return Result.Success();
  }

  /// <summary>
  /// Reverses a veto by play order. Restores the pick to the board and
  /// refunds the veto token to the original issuer.
  /// Commissioner-only / break-glass operation.
  /// </summary>
  public Result UndoVeto(int playOrder, SubDraftId? subDraftId)
  {
    if (Status != DraftPartStatus.InProgress)
    {
      return Result.Failure(DraftPartErrors.DraftNotStarted);
    }

    var pick = _picks.FirstOrDefault(p => p.PlayOrder == playOrder && p.SubDraftId == subDraftId);

    if (pick is null)
    {
      return Result.Failure(DraftPartErrors.PickNotFound(playOrder));
    }

    if (pick.CurrentVeto is null)
    {
      return Result.Failure(PickErrors.PickNotVetoed);
    }

    // Refund the veto token to the issuer before clearing the veto
    var issuerParticipant = _draftPartParticipants.FirstOrDefault(p =>
      p.Id == pick.CurrentVeto.IssuedByParticipantId
    );

    if (issuerParticipant is not null)
    {
      issuerParticipant.RefundVeto();
    }

    var result = pick.UndoVeto();

    if (result.IsFailure)
    {
      return result;
    }

    Raise(
      new VetoUndoDomainEvent(
        DraftPartId: Id.Value,
        DraftPartPublicId: PublicId,
        PickId: pick.Id.Value,
        PlayOrder: playOrder,
        TmdbId: pick.Movie.TmdbId ?? 0,
        DraftId: DraftId.Value,
        DraftPublicId: DraftPublicId,
        movieTitle: pick.Movie?.MovieTitle,
        subDraftId: pick.SubDraftId?.Value,
        subDraftPublicId: ResolveSubDraftPublicId(pick.SubDraftId)
      )
    );

    UpdatedAtUtc = DateTime.UtcNow;

    return Result.Success();
  }

  public Result ApplyVetoOverride(
    int playOrder,
    Participant by,
    int canonicalPolicyValue,
    string? actedByPublicId = null,
    string? fungibleTokenName = null
  )
  {
    if (DraftType == DraftType.SpeedDraft || DraftType == DraftType.Standard)
    {
      return Result.Failure(DraftPartErrors.VetoOverridesNotAllowedInSpeedDrafts);
    }

    if (Status != DraftPartStatus.InProgress)
    {
      return Result.Failure(DraftPartErrors.DraftNotStarted);
    }

    var pick = _picks.FirstOrDefault(p => p.PlayOrder == playOrder);

    if (pick is null)
    {
      return Result.Failure(DraftPartErrors.PickNotFound(playOrder));
    }

    if (pick.CurrentVeto is null)
    {
      return Result.Failure(DraftPartErrors.VetoNotFound(playOrder));
    }

    if (pick.PlayedByParticipant.ParticipantId == by)
    {
      return Result.Failure(DraftPartErrors.CannotOverrideOwnPick);
    }

    var participant = GetParticipantRequired(by);
    var budget = ResolvePartBudget(DraftType);

    if (!participant.CanUseVetoOverride(budget.MaxVetoOverrides))
    {
      return Result.Failure(DraftPartErrors.NoRemainingVetoOverrides);
    }

    var spentFromFungiblePool = participant.SpendVetoOverride(budget.MaxVetoOverrides);

    var overrideResults = pick.CurrentVeto.Override(
      by: by,
      actedByPublicId: actedByPublicId,
      note: spentFromFungiblePool ? fungibleTokenName : null,
      spentFromFungiblePool: spentFromFungiblePool
    );

    if (overrideResults.IsFailure)
    {
      participant.RefundVetoOverride(spentFromFungiblePool);
      return overrideResults;
    }

    if (pick.Movie?.TmdbId is not null)
    {
      Raise(
        new VetoOverrideAddedDomainEvent(
          draftPartId: Id.Value,
          draftPartPublicId: PublicId,
          tmdbId: pick.Movie.TmdbId.Value,
          participantId: pick.PlayedByParticipant.ParticipantId.Value,
          participantKind: pick.PlayedByParticipant.ParticipantKindValue.Value,
          draftId: DraftId.Value,
          draftPublicId: DraftPublicId,
          canonicalPolicyValue: canonicalPolicyValue,
          playOrder: pick.PlayOrder,
          movieTitle: pick.Movie?.MovieTitle
        )
      );
    }

    return Result.Success();
  }

  public Result ApplyCommissionerOverride(Pick pick)
  {
    ArgumentNullException.ThrowIfNull(pick);

    var overrideEntry = CommissionerOverride.Create(pick);

    if (overrideEntry.IsFailure)
    {
      return overrideEntry;
    }

    var applyResult = pick.ApplyCommissionerOverride(overrideEntry.Value);

    if (applyResult.IsFailure)
    {
      return applyResult;
    }

    var playedBy = GetParticipantRequired(pick.PlayedByParticipant.ParticipantId);

    playedBy.AddCommissionerOverride();

    Raise(
      new CommissionerOverrideAppliedDomainEvent(
        draftPartId: Id.Value,
        draftPartPublicId: PublicId,
        tmdbId: pick.Movie.TmdbId ?? 0,
        participantId: pick.PlayedByParticipant.ParticipantId.Value,
        draftId: DraftId.Value,
        draftPublicId: DraftPublicId,
        participantKind: pick.PlayedByParticipant.ParticipantKindValue.Value,
        moviePublicId: pick.Movie.PublicId,
        movieTitle: pick.Movie.MovieTitle,
        boardPosition: pick.Position,
        playOrder: pick.PlayOrder
      )
    );
    return Result.Success();
  }

  public bool TryGetRequiredMovieVersion(Guid movieId, out string versionName)
  {
    versionName = string.Empty;

    if (MovieVersionPolicyType != DraftPartMovieVersionPolicyType.PerMovieRequired)
    {
      return false;
    }

    var match = _requiredMovieVersions.FirstOrDefault(x => x.MovieId == movieId);
    if (match is null)
    {
      return false;
    }

    versionName = match.VersionName;

    return true;
  }

  internal Result SetRequiredMovieVersion(Guid movieId, string versionName)
  {
    if (movieId == Guid.Empty)
    {
      return Result.Failure(MovieErrors.MovieIdentifierRequired);
    }

    if (string.IsNullOrWhiteSpace(versionName))
    {
      return Result.Failure(MovieErrors.VersionIsRequiredByPolicy);
    }

    var trimmed = versionName.Trim();

    if (trimmed.Length > 100)
    {
      return Result.Failure(MovieErrors.VersionNameTooLong);
    }

    MovieVersionPolicyType = DraftPartMovieVersionPolicyType.PerMovieRequired;

    _requiredMovieVersions.RemoveAll(x => x.MovieId == movieId);
    _requiredMovieVersions.Add(new RequiredMovieVersion(movieId, trimmed));

    UpdatedAtUtc = DateTime.UtcNow;
    return Result.Success();
  }

  internal Result SetMovieVersionPolicyNone()
  {
    MovieVersionPolicyType = DraftPartMovieVersionPolicyType.None;
    UpdatedAtUtc = DateTime.UtcNow;
    _requiredMovieVersions.Clear();
    return Result.Success();
  }

  private Result<PickId> AddPickInternal(Pick pick, SubDraftId? subDraftId = null)
  {
    // Block duplicate position only if the existing pick at that slot landed.
    // A vetoed pick that is eligible for re-pick does not block the slot.
    var landedAtPosition = _picks.Any(p =>
      p.Position == pick.Position && p.SubDraftId == subDraftId && p.IsActiveOnFinalBoard
    );

    if (landedAtPosition)
    {
      return Result.Failure<PickId>(DraftPartErrors.PickPositionAlreadyExists(pick.Position));
    }

    if (pick.PlayOrder <= 0)
    {
      return Result.Failure<PickId>(DraftPartErrors.InvalidPickPlayOrder(pick.PlayOrder));
    }

    _picks.Add(pick);
    _picks.Sort((a, b) => a.Position.CompareTo(b.Position));
    UpdatedAtUtc = DateTime.UtcNow;

    return Result.Success(pick.Id);
  }

  private bool IsMovieAlreadyPickedInThisPart(Guid movieId, SubDraftId? subDraftId = null) =>
    _picks.Any(p => p.MovieId == movieId && p.SubDraftId == subDraftId && !p.IsEligibleForRePick);

  private PartBudget ResolvePartBudget(DraftType draftType)
  {
    var budget = SeriesPolicyRules.ComputePartBudget(draftType, Participants.Count);

    if (MaxCommunityPicks > 0 || MaxCommunityVetoes > 0)
    {
      return budget with
      {
        MaxCommunityPicks = MaxCommunityPicks,
        MaxCommunityVetoes = MaxCommunityVetoes,
      };
    }

    return budget;
  }

  private bool IsParticipantInThisPart(Participant participantId) =>
    _draftPartParticipants.Select(p => p.ParticipantId).Contains(participantId);

  private string? ResolveSubDraftPublicId(SubDraftId? subDraftId) =>
    subDraftId is null ? null : _subDrafts.FirstOrDefault(s => s.Id == subDraftId)?.PublicId;
}
