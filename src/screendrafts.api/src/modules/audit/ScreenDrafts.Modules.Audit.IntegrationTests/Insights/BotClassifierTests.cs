using ScreenDrafts.Modules.Audit.Domain.Insights;

namespace ScreenDrafts.Modules.Audit.IntegrationTests.Insights;

public sealed class BotClassifierTests
{
  [Theory]
  [InlineData(
    "Mozilla/5.0 (Linux; Android 6.0.1; Nexus 5X) AppleWebKit/537.36 Mobile Safari/537.36 (compatible; Googlebot/2.1; +http://www.google.com/bot.html)",
    BotCategory.Search,
    "Googlebot"
  )]
  [InlineData(
    "Mozilla/5.0 (compatible; AhrefsBot/7.0; +http://ahrefs.com/robot/)",
    BotCategory.SeoScraper,
    "AhrefsBot"
  )]
  [InlineData(
    "Mozilla/5.0 (compatible; ElevenLabsCrawler/1.0)",
    BotCategory.AiScraper,
    "ElevenLabsCrawler"
  )]
  [InlineData(
    "Mozilla/5.0 AppleWebKit/537.36 (KHTML, like Gecko; compatible; ClaudeBot/1.0; +claudebot@anthropic.com)",
    BotCategory.AiScraper,
    "ClaudeBot"
  )]
  [InlineData(
    "facebookexternalhit/1.1 (+http://www.facebook.com/externalhit_uatext.php)",
    BotCategory.LinkPreview,
    "Facebook link preview"
  )]
  public void Classify_KnownBot_ReturnsCategoryAndName(
    string userAgent,
    BotCategory category,
    string name
  )
  {
    var result = BotClassifier.Classify(userAgent);

    result.Category.Should().Be(category);
    result.Name.Should().Be(name);
    result.IsBot.Should().BeTrue();
  }

  [Theory]
  [InlineData("Mozilla/5.0 (compatible; MyCustomBot/1.2; +https://example.test)", "MyCustomBot")]
  [InlineData("python-requests/2.31.0", "python-requests")]
  [InlineData("curl/8.4.0", "curl")]
  [InlineData("Go-http-client/2.0", "Go-http-client")]
  public void Classify_UnlistedBot_ReturnsOtherBotWithProductName(string userAgent, string name)
  {
    var result = BotClassifier.Classify(userAgent);

    result.Category.Should().Be(BotCategory.OtherBot);
    result.Name.Should().Be(name);
  }

  [Theory]
  [InlineData(
    "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/126.0.0.0 Safari/537.36"
  )]
  [InlineData(
    "Mozilla/5.0 (iPhone; CPU iPhone OS 17_5 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/17.5 Mobile/15E148 Safari/604.1"
  )]
  public void Classify_Browser_ReturnsLikelyHuman(string userAgent)
  {
    var result = BotClassifier.Classify(userAgent);

    result.Category.Should().Be(BotCategory.LikelyHuman);
    result.IsBot.Should().BeFalse();
  }

  [Theory]
  [InlineData("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36")]
  [InlineData("Mozilla/5.0")]
  public void Classify_BrowserStringWithoutBrowserName_ReturnsSuspected(string userAgent)
  {
    var result = BotClassifier.Classify(userAgent);

    result.Category.Should().Be(BotCategory.Suspected);
    result.IsBot.Should().BeTrue();
  }

  [Theory]
  [InlineData(null)]
  [InlineData("")]
  [InlineData("   ")]
  public void Classify_MissingUserAgent_ReturnsOtherBot(string? userAgent)
  {
    var result = BotClassifier.Classify(userAgent);

    result.Category.Should().Be(BotCategory.OtherBot);
    result.Name.Should().Be("(no user agent)");
  }

  [Fact]
  public void Classify_IsCaseInsensitive()
  {
    BotClassifier.Classify("ahrefsbot").Category.Should().Be(BotCategory.SeoScraper);
  }
}
