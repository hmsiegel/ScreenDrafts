namespace ScreenDrafts.Modules.Audit.Infrastructure.Cloudflare;

internal sealed class CloudflareOptions
{
  public const string SectionName = "Audit:Cloudflare";

  /// <summary>Zone ID of screen-drafts.com (Cloudflare dashboard, zone overview, right sidebar).</summary>
  public string ZoneId { get; init; } = string.Empty;

  /// <summary>API token with Zone > Analytics > Read. Comes from the Audit__Cloudflare__ApiToken secret file.</summary>
  public string ApiToken { get; init; } = string.Empty;

  /// <summary>UI hostnames to count, for example screen-drafts.com and www.screen-drafts.com.</summary>
  public string[] Hosts { get; init; } = [];
}
