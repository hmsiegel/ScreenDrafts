namespace ScreenDrafts.Modules.Drafts.Features.DraftParts.GamePlay.GetDraftPartGamePlay;

internal sealed record GameplayParticipantResponse
{
  public Guid ParticipantId { get; init; }
  public string? ParticipantPublicId { get; init; }
  public int ParticipantKind { get; init; }
  public string ParticipantName { get; init; } = default!;
  public int VetoTokensRemaining { get; init; }
  public int OverrideTokensRemaining { get; init; }

  /// <summary>
  /// Vetoes carried in from the previous part/draft, distinct from the
  /// part's flat starting allotment. Exposed separately from
  /// VetoTokensRemaining (a net total) because consumers like the patter
  /// drawer need to say "you're rolling in a veto" specifically — a fact
  /// about provenance that the aggregate total cannot recover once
  /// starting/rolling-in/awarded/used are all summed together.
  /// </summary>
  public int VetoesRollingIn { get; init; }

  /// <summary>
  /// Veto overrides carried in from the previous part/draft. See
  /// VetoesRollingIn for why this is exposed separately from
  /// OverrideTokensRemaining.
  /// </summary>
  public int VetoOverridesRollingIn { get; init; }

  /// <summary>
  /// Remaining balance of this participant's fungible token (BUV/Rabbit's Foot-style),
  /// spendable as either a veto or an override. 0 for the overwhelming majority of
  /// participants who aren't on a fungible-token draft — see
  /// GetDraftPartGameplayResponse.FungibleTokenName for whether one applies at all.
  /// Mirrors VetoTokensRemaining/OverrideTokensRemaining: a net total across
  /// starting/rolling-in/awarded/used.
  /// </summary>
  public int FungibleTokensRemaining { get; init; }

  /// <summary>
  /// Fungible tokens carried in from a completed prior part of this same draft. See
  /// VetoesRollingIn for why this is exposed separately from FungibleTokensRemaining —
  /// same provenance reasoning applies. Always 0 for single-part drafts (e.g. the Reiner
  /// Run) since there's no prior part to roll in from.
  /// </summary>
  public int FungibleTokensRollingIn { get; init; }

  /// <summary>
  /// True when this drafter cancelled and only supplied a pick. Phantoms skip trivia and
  /// do not hold a board position.
  /// </summary>
  public bool IsPhantom { get; init; }
}
