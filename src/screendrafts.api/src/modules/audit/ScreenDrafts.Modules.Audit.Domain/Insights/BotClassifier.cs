namespace ScreenDrafts.Modules.Audit.Domain.Insights;

/// <summary>
/// Labels a request by its user-agent string. User agents are self-reported and can be spoofed,
/// so treat the result as "claims to be", not proof.
/// </summary>
public static class BotClassifier
{
  private const int MaxNameLength = 40;

  // Order matters: the first match wins. Keep the names in step with BLOCKED_BOTS in robots.txt.
  private static readonly (string Token, string Name, BotCategory Category)[] KnownBots =
  [
    ("Googlebot", "Googlebot", BotCategory.Search),
    ("bingbot", "Bingbot", BotCategory.Search),
    ("DuckDuckBot", "DuckDuckBot", BotCategory.Search),
    ("Applebot", "Applebot", BotCategory.Search),
    ("YandexBot", "YandexBot", BotCategory.Search),
    ("Baiduspider", "Baiduspider", BotCategory.Search),
    ("AhrefsBot", "AhrefsBot", BotCategory.SeoScraper),
    ("SemrushBot", "SemrushBot", BotCategory.SeoScraper),
    ("MJ12bot", "MJ12bot", BotCategory.SeoScraper),
    ("DotBot", "DotBot", BotCategory.SeoScraper),
    ("BLEXBot", "BLEXBot", BotCategory.SeoScraper),
    ("GPTBot", "GPTBot", BotCategory.AiScraper),
    ("ChatGPT-User", "ChatGPT-User", BotCategory.AiScraper),
    ("OAI-SearchBot", "OAI-SearchBot", BotCategory.AiScraper),
    ("ClaudeBot", "ClaudeBot", BotCategory.AiScraper),
    ("anthropic-ai", "anthropic-ai", BotCategory.AiScraper),
    ("CCBot", "CCBot", BotCategory.AiScraper),
    ("Bytespider", "Bytespider", BotCategory.AiScraper),
    ("Amazonbot", "Amazonbot", BotCategory.AiScraper),
    ("PerplexityBot", "PerplexityBot", BotCategory.AiScraper),
    ("ElevenLabsCrawler", "ElevenLabsCrawler", BotCategory.AiScraper),
    ("facebookexternalhit", "Facebook link preview", BotCategory.LinkPreview),
    ("Twitterbot", "Twitterbot", BotCategory.LinkPreview),
    ("Slackbot", "Slackbot", BotCategory.LinkPreview),
    ("Discordbot", "Discordbot", BotCategory.LinkPreview),
    ("LinkedInBot", "LinkedInBot", BotCategory.LinkPreview),
    ("WhatsApp", "WhatsApp link preview", BotCategory.LinkPreview),
  ];

  // Catch-all markers for bots that are not on the list above.
  private static readonly string[] GenericTokens =
  [
    "bot",
    "crawl",
    "spider",
    "scrape",
    "headless",
    "python-requests",
    "curl/",
    "wget",
    "go-http-client",
  ];

  public static BotClassification Classify(string? userAgent)
  {
    if (string.IsNullOrWhiteSpace(userAgent))
    {
      return new BotClassification(BotCategory.OtherBot, "(no user agent)");
    }

    foreach (var (token, name, category) in KnownBots)
    {
      if (userAgent.Contains(token, StringComparison.OrdinalIgnoreCase))
      {
        return new BotClassification(category, name);
      }
    }

    var genericToken = GenericTokens.FirstOrDefault(token =>
      userAgent.Contains(token, StringComparison.OrdinalIgnoreCase)
    );

    if (genericToken is not null)
    {
      return new BotClassification(
        BotCategory.OtherBot,
        ExtractProductName(userAgent, genericToken)
      );
    }

    if (LooksForged(userAgent))
    {
      return new BotClassification(BotCategory.Suspected, "Incomplete browser string");
    }

    return new BotClassification(BotCategory.LikelyHuman, "Browser");
  }

  // Real browsers always name their engine or product after "Mozilla/5.0 (...)".
  // A bare "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36" is a script copying the prefix.
  private static readonly string[] BrowserMarkers =
  [
    "Chrome/",
    "Safari/",
    "Firefox/",
    "Version/",
    "Edg/",
    "EdgA/",
    "OPR/",
    "Trident/",
    "Gecko/",
  ];

  private static bool LooksForged(string userAgent) =>
    userAgent.StartsWith("Mozilla/", StringComparison.OrdinalIgnoreCase)
    && !BrowserMarkers.Any(marker =>
      userAgent.Contains(marker, StringComparison.OrdinalIgnoreCase)
    );

  // "Mozilla/5.0 (compatible; MyBot/1.2; +https://x.test)" -> "MyBot"
  private static string ExtractProductName(string userAgent, string token)
  {
    var parts = userAgent.Split(
      [' ', ';', '(', ')'],
      StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries
    );

    foreach (var part in parts)
    {
      if (!part.Contains(token, StringComparison.OrdinalIgnoreCase))
      {
        continue;
      }

      var slash = part.IndexOf('/', StringComparison.Ordinal);
      var name = slash > 0 ? part[..slash] : part;
      return name.Length > MaxNameLength ? name[..MaxNameLength] : name;
    }

    return token.TrimEnd('/');
  }
}
