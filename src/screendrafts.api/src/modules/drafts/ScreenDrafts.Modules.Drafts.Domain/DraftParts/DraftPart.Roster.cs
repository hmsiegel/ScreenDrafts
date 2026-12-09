namespace ScreenDrafts.Modules.Drafts.Domain.DraftParts;

public sealed partial class DraftPart
{
  private readonly List<DraftHost> _draftHosts = [];
  private readonly List<DraftPartParticipant> _draftPartParticipants = [];

  public int TotalDrafters => Participants.Count(p => p.Kind == ParticipantKind.Drafter);
  public int TotalDrafterTeams => Participants.Count(p => p.Kind == ParticipantKind.Team);
  public int TotalHosts => DraftHosts.Count;
  public int TotalParticipants => Participants.Count;

  /// <summary>
  /// Drafters and teams that hold a board position. A phantom drafter makes no
  /// picks and takes no position, so they are excluded.
  /// </summary>
  public int PositionHolderCount =>
    _draftPartParticipants.Count(p =>
      !p.IsPhantom
      && (
        p.ParticipantKindValue == ParticipantKind.Drafter
        || p.ParticipantKindValue == ParticipantKind.Team
      )
    );

  public IReadOnlyCollection<DraftHost> DraftHosts => _draftHosts;
  public DraftHost? PrimaryHost => _draftHosts.FirstOrDefault(h => h.Role == HostRole.Primary);
  public IEnumerable<DraftHost> CoHosts => _draftHosts.Where(h => h.Role == HostRole.CoHost);

  public bool IsPrimaryHost(string hostPublicId) => PrimaryHost?.Host.PublicId == hostPublicId;

  public IReadOnlyCollection<Participant> Participants =>
    _draftPartParticipants.Select(dp => dp.ParticipantId).ToList().AsReadOnly();

  public Result SetParticipants(IReadOnlyList<Participant> participants)
  {
    Guard.Against.Null(participants);

    var existing = _draftPartParticipants.Select(dp => dp.ParticipantId).ToHashSet();

    _draftPartParticipants.Clear();
    _draftPartParticipants.AddRange(participants.Select(p => DraftPartParticipant.Create(this, p)));

    foreach (var participant in participants.Where(participant => !existing.Contains(participant)))
    {
      Raise(
        new ParticipantAddedDomainEvent(
          draftPartId: Id.Value,
          participantIdValue: participant.Value,
          participantKind: participant.Kind
        )
      );
    }

    return Result.Success();
  }

  public Result AddParticipant(Participant participant)
  {
    Guard.Against.Null(participant);
    if (_draftPartParticipants.Any(dp => dp.ParticipantId == participant))
    {
      return Result.Failure(DraftPartErrors.ParticipantAlreadyAdded(participant.Value));
    }
    _draftPartParticipants.Add(DraftPartParticipant.Create(this, participant));

    UpdatedAtUtc = DateTime.UtcNow;

    Raise(
      new ParticipantAddedDomainEvent(
        draftPartId: Id.Value,
        participantIdValue: participant.Value,
        participantKind: participant.Kind
      )
    );

    return Result.Success();
  }

  public Result SetParticipantAward(Participant participant, bool isVeto)
  {
    var p = GetParticipantRequired(participant);
    p.GrantAward(isVeto);

    UpdatedAtUtc = DateTime.UtcNow;
    return Result.Success();
  }

  public Result RevokeParticipantAward(Participant participant, bool isVeto)
  {
    var p = GetParticipantRequired(participant);
    p.RevokeAward(isVeto);
    UpdatedAtUtc = DateTime.UtcNow;
    return Result.Success();
  }

  /// <summary>
  /// Grants an extra fungible token via draft position award (post-trivia) — e.g. "one
  /// drafter gets an extra BUV." Separate from SetParticipantAward since the fungible pool
  /// isn't a third value of that method's isVeto bool, it's a third pool entirely.
  /// </summary>
  public Result SetParticipantFungibleTokenAward(Participant participant)
  {
    var p = GetParticipantRequired(participant);
    p.GrantFungibleTokenAward();

    UpdatedAtUtc = DateTime.UtcNow;
    return Result.Success();
  }

  public Result RevokeParticipantFungibleTokenAward(Participant participant)
  {
    var p = GetParticipantRequired(participant);
    p.RevokeFungibleTokenAward();

    UpdatedAtUtc = DateTime.UtcNow;
    return Result.Success();
  }

  public Result RemoveParticipant(Participant participant)
  {
    Guard.Against.Null(participant);
    var link = _draftPartParticipants.FirstOrDefault(dp => dp.ParticipantId == participant);
    if (link is null)
    {
      return Result.Failure(DraftPartErrors.ParticipantNotFound(participant.Value));
    }
    _draftPartParticipants.Remove(link);
    return Result.Success();
  }

  public bool HasParticipant(Participant participant)
  {
    Guard.Against.Null(participant);
    return _draftPartParticipants.Any(dp => dp.ParticipantId == participant);
  }

  public Result SetPhantomParticipant(Participant participant, bool isPhantom)
  {
    Guard.Against.Null(participant);

    if (participant.Kind != ParticipantKind.Drafter)
    {
      return Result.Failure(DraftPartErrors.OnlyDraftersCanBePhantoms);
    }

    var link = FindParticipant(participant);

    if (link is null)
    {
      return Result.Failure(DraftPartErrors.ParticipantNotFound(participant.Value));
    }

    // Starting vetoes are only restored by Start, so clearing the mark on a started part would
    // leave the drafter at 0.
    if (!isPhantom && link.IsPhantom && Status != DraftPartStatus.Created)
    {
      return Result.Failure(DraftPartErrors.PhantomCannotBeClearedAfterStart);
    }

    link.SetPhantom(isPhantom);

    UpdatedAtUtc = DateTime.UtcNow;

    return Result.Success();
  }

  /// <summary>
  /// fungibleTokens grants a single token spendable as either a veto or a veto override,
  /// used by Legends Super Draft-style formats in place of a normal starting veto (pass
  /// startingVetoes: 0 alongside it — see SetDraftPartStatusCommandHandler.ApplyRolloversAsync).
  /// Defaults to 0 for every other format.
  /// </summary>
  public Result InitializeParticipantVetoes(
    Participant participant,
    int startingVetoes,
    int vetoesRollingIn,
    int vetoOverridesRollingIn,
    int fungibleTokens = 0,
    int fungibleTokensRollingIn = 0
  )
  {
    if (!IsParticipantInThisPart(participant))
    {
      return Result.Failure(DraftPartErrors.ParticipantDoesNotBelongToThisDraftPart(participant));
    }

    var p = GetParticipantRequired(participant);
    p.InitializeVetoes(
      startingVetoes,
      vetoesRollingIn,
      vetoOverridesRollingIn,
      fungibleTokens,
      fungibleTokensRollingIn
    );

    UpdatedAtUtc = DateTime.UtcNow;
    return Result.Success();
  }

  internal DraftPartParticipant GetParticipantRequired(Participant participantId)
  {
    var participant = _draftPartParticipants.FirstOrDefault(dp =>
      dp.ParticipantIdValue == participantId.Value
    );
    return participant is null
      ? throw new ArgumentException(
        $"Participant not found: {participantId}",
        nameof(participantId)
      )
      : participant;
  }

  public DraftPartParticipant? FindParticipant(Participant participant) =>
    _draftPartParticipants.FirstOrDefault(dp => dp.ParticipantId == participant);

  // Hosts
  public Result SetPrimaryHost(Host host)
  {
    Guard.Against.Null(host);

    if (PrimaryHost is not null && PrimaryHost.HostId == host.Id)
    {
      return Result.Success();
    }

    if (PrimaryHost is not null)
    {
      return Result.Failure(DraftErrors.PrimaryHostAlreadySet(PrimaryHost.HostId.Value));
    }

    _draftHosts.Add(DraftHost.CreatePrimary(this, host));

    UpdatedAtUtc = DateTime.UtcNow;

    Raise(new HostAddedDomainEvent(Id.Value, host.Id.Value));

    return Result.Success();
  }

  public Result AddCoHost(Host host)
  {
    Guard.Against.Null(host);
    if (_draftHosts.Any(h => h.HostId == host.Id && h.Role == HostRole.CoHost))
    {
      return Result.Failure(DraftErrors.HostAlreadyAdded(host.Id.Value));
    }

    _draftHosts.Add(DraftHost.CreateCoHost(this, host));
    UpdatedAtUtc = DateTime.UtcNow;
    Raise(new HostAddedDomainEvent(Id.Value, host.Id.Value));
    return Result.Success();
  }

  public Result RemoveHost(HostId hostId)
  {
    Guard.Against.Null(hostId);

    var link = _draftHosts.FirstOrDefault(h => h.HostId == hostId);

    if (link is null)
    {
      return Result.Failure(HostErrors.NotFound(hostId.Value));
    }

    _draftHosts.Remove(link);

    UpdatedAtUtc = DateTime.UtcNow;

    Raise(new HostRemovedDomainEvent(Id.Value, hostId.Value));

    return Result.Success();
  }
}
