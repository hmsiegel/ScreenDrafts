namespace ScreenDrafts.Modules.Audit.Features.Insights.GetEdgeTrafficInsights;

internal sealed record EdgeProbing
{
  /// <summary>Requests for paths that only a scanner asks for. A lower bound: it counts the busiest paths only.</summary>
  public long Requests { get; init; }

  /// <summary>Share of all page requests, from 0 to 1.</summary>
  public double Share { get; init; }

  public long DistinctPaths { get; init; }
  public IReadOnlyList<EdgeTrafficPath> TopPaths { get; init; } = [];
}
