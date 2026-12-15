using ScreenDrafts.Modules.Audit.Domain.Insights;
using ScreenDrafts.Modules.Audit.Features.Insights.GetBotInsights;
using ScreenDrafts.Modules.Audit.Features.Insights.GetEdgeTrafficInsights;

namespace ScreenDrafts.Modules.Audit.IntegrationTests.Insights;

public sealed class EdgeInsightsBuilderTests
{
  private const string Browser = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) Chrome/126.0.0.0 Safari/537.36";
  private const string Googlebot = "Mozilla/5.0 (compatible; Googlebot/2.1; +http://www.google.com/bot.html)";
  private const string ElevenLabs = "Mozilla/5.0 (compatible; ElevenLabsCrawler/1.0)";
  private const string Ahrefs = "Mozilla/5.0 (compatible; AhrefsBot/7.0)";

  private static readonly DateTime LastDay = new(2026, 12, 14, 0, 0, 0, DateTimeKind.Utc);

  [Fact]
  public void BotBuild_LabelsBlockedAndServedBots()
  {
    var groups = new List<EdgeDailyGroup>
    {
      new(LastDay, ElevenLabs, 403, 100),
      new(LastDay.AddDays(-1), Googlebot, 200, 50),
      new(LastDay, Browser, 200, 20),
    };

    var result = GetBotInsightsQueryHandler.Build(groups, LastDay);

    result.Bots.Should().HaveCount(2);
    result.Bots[0].Name.Should().Be("ElevenLabsCrawler");
    result.Bots[0].Verdict.Should().Be("Blocked");
    result.Bots[0].Refused.Should().Be(100);
    result.Bots[1].Name.Should().Be("Googlebot");
    result.Bots[1].Verdict.Should().Be("Getting through");
    result.Bots[1].Served.Should().Be(50);
    result.HumanRequests.Should().Be(20);
    result.BotRequests.Should().Be(150);
  }

  [Fact]
  public void BotBuild_ComparesAgainstThePreviousSevenDays()
  {
    var groups = new List<EdgeDailyGroup>
    {
      new(LastDay, Ahrefs, 403, 10),
      new(LastDay.AddDays(-7), Ahrefs, 200, 90),
    };

    var result = GetBotInsightsQueryHandler.Build(groups, LastDay);

    result.Bots.Should().ContainSingle();
    result.Bots[0].Requests.Should().Be(10);
    result.Bots[0].PreviousRequests.Should().Be(90);
  }

  [Fact]
  public void BotBuild_IgnoresBotsSeenOnlyInThePreviousWindow()
  {
    var groups = new List<EdgeDailyGroup> { new(LastDay.AddDays(-10), Ahrefs, 200, 40) };

    var result = GetBotInsightsQueryHandler.Build(groups, LastDay);

    result.Bots.Should().BeEmpty();
  }

  [Fact]
  public void TrafficBuild_SplitsBotsFromHumansPerDay_AndFillsEmptyDays()
  {
    var firstDay = LastDay.AddDays(-2);
    var groups = new List<EdgeDailyGroup>
    {
      new(LastDay, Browser, 200, 30),
      new(LastDay, Googlebot, 200, 70),
      new(LastDay, ElevenLabs, 403, 5),
    };
    var paths = new List<EdgePathGroup> { new("/", 60), new("/media/m_1", 40) };

    var result = GetEdgeTrafficInsightsQueryHandler.Build(groups, paths, firstDay, 3);

    result.Days.Should().HaveCount(3);
    result.Days[0].Total.Should().Be(0);
    result.Days[2].Total.Should().Be(105);
    result.Days[2].Bots.Should().Be(75);
    result.Days[2].LikelyHuman.Should().Be(30);
    result.StatusMix.Ok2xx.Should().Be(100);
    result.StatusMix.ClientError4xx.Should().Be(5);
    result.TopPaths.Should().HaveCount(2);
    result.TotalRequests.Should().Be(105);
    result.BotRequests.Should().Be(75);
  }

  [Fact]
  public void TrafficBuild_ListsTopHumanAgents_ExcludingBots()
  {
    var groups = new List<EdgeDailyGroup>
    {
      new(LastDay, Browser, 200, 30),
      new(LastDay, Browser, 429, 10),
      new(LastDay, Googlebot, 200, 70),
    };

    var result = GetEdgeTrafficInsightsQueryHandler.Build(groups, [], LastDay, 1);

    result.TopHumanAgents.Should().ContainSingle();
    result.TopHumanAgents[0].Requests.Should().Be(40);
    result.TopHumanAgents[0].Refused.Should().Be(10);
  }

  [Fact]
  public void TrafficBuild_CountsProbingRequestsAndTheirShare()
  {
    var groups = new List<EdgeDailyGroup> { new(LastDay, Browser, 200, 100) };
    var paths = new List<EdgePathGroup>
    {
      new("/", 60),
      new("/.env", 25),
      new("/db.sql.gz", 15),
    };

    var result = GetEdgeTrafficInsightsQueryHandler.Build(groups, paths, LastDay, 1);

    result.Probing.Requests.Should().Be(40);
    result.Probing.DistinctPaths.Should().Be(2);
    result.Probing.Share.Should().BeApproximately(0.4, 0.0001);
    result.Probing.TopPaths[0].Path.Should().Be("/.env");
  }
}
