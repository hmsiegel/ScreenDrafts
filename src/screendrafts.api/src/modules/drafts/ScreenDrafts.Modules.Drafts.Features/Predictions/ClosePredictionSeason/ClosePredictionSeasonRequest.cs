namespace ScreenDrafts.Modules.Drafts.Features.Predictions.ClosePredictionSeason;

internal sealed record ClosePredictionSeasonRequest
{
  [FromRoute(Name = "publicId")]
  public string SeasonPublicId { get; init; } = default!;

  public DateOnly EndsOn { get; init; }
}
