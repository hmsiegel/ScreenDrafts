namespace ScreenDrafts.Modules.Audit.Features.Insights.GetEdgeTrafficInsights;

internal sealed class GetEdgeTrafficInsightsQueryHandler(EdgeTrafficReader reader)
  : IQueryHandler<GetEdgeTrafficInsightsQuery, GetEdgeTrafficInsightsResponse>
{
  private const int TopPathLimit = 25;
  private const int TopAgentLimit = 10;
  private const int TopProbeLimit = 10;
  private const int ProbeScanLimit = 1000;

  private readonly EdgeTrafficReader _reader = reader;

  public async Task<Result<GetEdgeTrafficInsightsResponse>> Handle(
    GetEdgeTrafficInsightsQuery request,
    CancellationToken cancellationToken
  )
  {
    var days = InsightsRange.Normalize(request.Days);

    var groups = await _reader.GetDailyGroupsAsync(days, cancellationToken);
    if (groups.IsFailure)
    {
      return Result.Failure<GetEdgeTrafficInsightsResponse>(groups.Errors);
    }

    var paths = await _reader.GetTopPathsAsync(days, ProbeScanLimit, cancellationToken);
    if (paths.IsFailure)
    {
      return Result.Failure<GetEdgeTrafficInsightsResponse>(paths.Errors);
    }

    var (first, _) = _reader.Window(days);

    return Build(groups.Value, paths.Value, first, days);
  }

  internal static GetEdgeTrafficInsightsResponse Build(
    IReadOnlyList<EdgeDailyGroup> groups,
    IReadOnlyList<EdgePathGroup> paths,
    DateTime firstDay,
    int days
  )
  {
    var botByAgent = new Dictionary<string, bool>(StringComparer.Ordinal);

    bool IsBot(string userAgent)
    {
      if (!botByAgent.TryGetValue(userAgent, out var isBot))
      {
        isBot = BotClassifier.Classify(userAgent).IsBot;
        botByAgent[userAgent] = isBot;
      }

      return isBot;
    }

    var byDay = groups
      .GroupBy(g => g.Day.Date)
      .ToDictionary(
        g => g.Key,
        g => (Total: g.Sum(x => x.Count), Bots: g.Where(x => IsBot(x.UserAgent)).Sum(x => x.Count))
      );

    var series = Enumerable
      .Range(0, days)
      .Select(i => firstDay.AddDays(i))
      .Select(day =>
      {
        var (total, bots) = byDay.TryGetValue(day, out var value) ? value : (0L, 0L);

        return new EdgeTrafficDay
        {
          Date = DateOnly.FromDateTime(day),
          Total = total,
          Bots = bots,
          LikelyHuman = total - bots,
        };
      })
      .ToList();

    return new GetEdgeTrafficInsightsResponse
    {
      Days = series,
      StatusMix = new EdgeStatusMix
      {
        Ok2xx = SumStatus(groups, 200, 299),
        Redirect3xx = SumStatus(groups, 300, 399),
        ClientError4xx = SumStatus(groups, 400, 499),
        ServerError5xx = SumStatus(groups, 500, 599),
      },
      TopPaths =
      [
        .. paths
          .Take(TopPathLimit)
          .Select(p => new EdgeTrafficPath { Path = p.Path, Requests = p.Count }),
      ],
      Probing = BuildProbing(paths, series.Sum(d => d.Total)),
      TopHumanAgents =
      [
        .. groups
          .Where(g => !IsBot(g.UserAgent))
          .GroupBy(g => g.UserAgent)
          .Select(g => new EdgeTrafficAgent
          {
            UserAgent = g.Key,
            Requests = g.Sum(x => x.Count),
            Refused = g.Where(x => x.Status >= 400 && x.Status <= 499).Sum(x => x.Count),
          })
          .OrderByDescending(a => a.Requests)
          .Take(TopAgentLimit),
      ],
      TotalRequests = series.Sum(d => d.Total),
      BotRequests = series.Sum(d => d.Bots),
    };
  }

  private static EdgeProbing BuildProbing(IReadOnlyList<EdgePathGroup> paths, long totalRequests)
  {
    var probes = paths.Where(p => ProbePathClassifier.IsProbe(p.Path)).ToList();
    var requests = probes.Sum(p => p.Count);

    return new EdgeProbing
    {
      Requests = requests,
      Share = totalRequests == 0 ? 0 : (double)requests / totalRequests,
      DistinctPaths = probes.Count,
      TopPaths =
      [
        .. probes
          .OrderByDescending(p => p.Count)
          .Take(TopProbeLimit)
          .Select(p => new EdgeTrafficPath { Path = p.Path, Requests = p.Count }),
      ],
    };
  }

  private static long SumStatus(IReadOnlyList<EdgeDailyGroup> groups, int from, int to) =>
    groups.Where(g => g.Status >= from && g.Status <= to).Sum(g => g.Count);
}
