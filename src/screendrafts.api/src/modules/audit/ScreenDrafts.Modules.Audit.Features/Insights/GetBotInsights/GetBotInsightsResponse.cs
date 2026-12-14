namespace ScreenDrafts.Modules.Audit.Features.Insights.GetBotInsights;

internal sealed record GetBotInsightsResponse
{
  public IReadOnlyList<BotInsightsRow> Bots { get; init; } = [];
  public IReadOnlyList<BotInsightsCategory> Categories { get; init; } = [];
  public long HumanRequests { get; init; }
  public long BotRequests { get; init; }
}

internal sealed record BotInsightsRow
{
  public string Name { get; init; } = string.Empty;
  public string Category { get; init; } = string.Empty;

  /// <summary>Page requests in the last 7 days (today included).</summary>
  public long Requests { get; init; }

  /// <summary>Page requests in the 7 days before that.</summary>
  public long PreviousRequests { get; init; }

  /// <summary>2xx and 3xx responses in the last 7 days: the bot got a page.</summary>
  public long Served { get; init; }

  /// <summary>4xx responses in the last 7 days: the bot was refused.</summary>
  public long Refused { get; init; }

  /// <summary>5xx responses in the last 7 days.</summary>
  public long Errors { get; init; }

  /// <summary>"Getting through", "Blocked" or "Mixed".</summary>
  public string Verdict { get; init; } = string.Empty;
}

internal sealed record BotInsightsCategory
{
  public string Category { get; init; } = string.Empty;
  public long Requests { get; init; }
}
