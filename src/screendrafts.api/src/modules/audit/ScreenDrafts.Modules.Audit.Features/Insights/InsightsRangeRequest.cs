namespace ScreenDrafts.Modules.Audit.Features.Insights;

/// <summary>Shared request for the insights endpoints. Only 7, 14 and 30 days are allowed; anything else becomes 14.</summary>
internal sealed record InsightsRangeRequest
{
  [FromQuery(Name = "days")]
  public int Days { get; init; } = InsightsRange.DefaultDays;
}

internal static class InsightsRange
{
  internal const int DefaultDays = 14;

  internal static int Normalize(int days) => days is 7 or 14 or 30 ? days : DefaultDays;
}
