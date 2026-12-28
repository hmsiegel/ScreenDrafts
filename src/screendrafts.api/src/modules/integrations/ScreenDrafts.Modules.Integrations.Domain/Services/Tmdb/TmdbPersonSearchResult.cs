namespace ScreenDrafts.Modules.Integrations.Domain.Services.Tmdb;

/// <summary>A TMDb person search hit that has an IMDb ID.</summary>
public sealed record TmdbPersonSearchResult
{
  public string ImdbId { get; init; } = string.Empty;
  public string Name { get; init; } = string.Empty;
  public string? Department { get; init; }
#pragma warning disable CA1056 // URI-like properties should not be strings
  public string? PhotoUrl { get; init; }
#pragma warning restore CA1056 // URI-like properties should not be strings
}
