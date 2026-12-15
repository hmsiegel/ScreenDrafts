using FastEndpoints;
using ScreenDrafts.Common.Abstractions.Results;
using ScreenDrafts.Modules.Audit.Domain.Insights;

namespace ScreenDrafts.Modules.Audit.Features.Insights.GetBotInsights;

internal sealed record GetBotInsightsQuery : IQuery<GetBotInsightsResponse>;

internal sealed class GetBotInsightsQueryHandler(EdgeTrafficReader reader)
  : IQueryHandler<GetBotInsightsQuery, GetBotInsightsResponse>
{
  private const int WindowDays = 7;
  private const int RowLimit = 25;
  private const string GettingThrough = "Getting through";
  private const string Blocked = "Blocked";
  private const string Mixed = "Mixed";

  private readonly EdgeTrafficReader _reader = reader;

  public async Task<Result<GetBotInsightsResponse>> Handle(
    GetBotInsightsQuery request,
    CancellationToken cancellationToken
  )
  {
    // 14 days: the last 7 plus the 7 before, to show the change.
    var groups = await _reader.GetDailyGroupsAsync(WindowDays * 2, cancellationToken);
    if (groups.IsFailure)
    {
      return Result.Failure<GetBotInsightsResponse>(groups.Errors);
    }

    var (_, last) = _reader.Window(WindowDays * 2);

    return Build(groups.Value, last);
  }

  internal static GetBotInsightsResponse Build(
    IReadOnlyList<EdgeDailyGroup> groups,
    DateTime lastDay
  )
  {
    var currentStart = lastDay.AddDays(-(WindowDays - 1));

    var classified = groups
      .Select(g => (Group: g, Match: BotClassifier.Classify(g.UserAgent)))
      .ToList();

    var current = classified.Where(x => x.Group.Day.Date >= currentStart).ToList();
    var previous = classified.Where(x => x.Group.Day.Date < currentStart).ToList();

    var rows = current
      .Where(x => x.Match.IsBot)
      .GroupBy(x => (x.Match.Name, x.Match.Category))
      .Select(g =>
      {
        var requests = g.Sum(x => x.Group.Count);
        var served = g.Where(x => x.Group.Status < 400).Sum(x => x.Group.Count);
        var refused = g.Where(x => x.Group.Status is >= 400 and < 500).Sum(x => x.Group.Count);
        var errors = g.Where(x => x.Group.Status >= 500).Sum(x => x.Group.Count);
        var before = previous
          .Where(x => x.Match.Name == g.Key.Name && x.Match.Category == g.Key.Category)
          .Sum(x => x.Group.Count);

        return new BotInsightsRow
        {
          Name = g.Key.Name,
          Category = g.Key.Category.ToString(),
          Requests = requests,
          PreviousRequests = before,
          Served = served,
          Refused = refused,
          Errors = errors,
          Verdict = Verdict(requests, served, refused),
        };
      })
      .OrderByDescending(r => r.Requests)
      .ToList();

    var categories = current
      .Where(x => x.Match.IsBot)
      .GroupBy(x => x.Match.Category)
      .Select(g => new BotInsightsCategory
      {
        Category = g.Key.ToString(),
        Requests = g.Sum(x => x.Group.Count),
      })
      .OrderByDescending(c => c.Requests)
      .ToList();

    return new GetBotInsightsResponse
    {
      Bots = [.. rows.Take(RowLimit)],
      Categories = categories,
      BotRequests = rows.Sum(r => r.Requests),
      HumanRequests = current.Where(x => !x.Match.IsBot).Sum(x => x.Group.Count),
    };
  }

  private static string Verdict(long requests, long served, long refused)
  {
    if (requests == 0)
    {
      return Mixed;
    }

    if (served * 2 >= requests)
    {
      return GettingThrough;
    }

    return refused * 2 >= requests ? Blocked : Mixed;
  }
}

internal sealed class Endpoint : ScreenDraftsEndpointWithoutRequest<GetBotInsightsResponse>
{
  public override void Configure()
  {
    Get(AuditRoutes.InsightsBots);
    Description(x =>
    {
      x.WithTags(AuditOpenApi.Tag)
        .WithName(AuditOpenApi.Names.Audit_GetBotInsights)
        .Produces<GetBotInsightsResponse>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden);
    });
    Policies(AuditAuth.Permission.AuditRead);
  }

  public override async Task HandleAsync(CancellationToken ct)
  {
    var result = await Sender.Send(new GetBotInsightsQuery(), ct);

    await this.SendOkAsync(result, ct);
  }
}

internal sealed class Summary : Summary<Endpoint>
{
  public Summary()
  {
    Summary = "Get crawler activity from the Cloudflare edge.";
    Description =
      "Returns bots by user agent for the last 7 days against the 7 before, with how many requests were served, refused or errored. User agents are self-reported.";
    Response<GetBotInsightsResponse>(StatusCodes.Status200OK);
    Response(StatusCodes.Status401Unauthorized);
    Response(StatusCodes.Status403Forbidden);
  }
}
