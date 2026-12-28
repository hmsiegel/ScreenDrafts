namespace ScreenDrafts.Modules.Integrations.IntegrationTests.Doubles;

public sealed class FakeTmdbService : ITmdbService
{
  private IReadOnlyList<TmdbSearchResult> _searchResults = [];
  private TmdbSearchResult? _findResult;
  private TmdbMediaDetails? _details;

  public void SetSearchResults(IReadOnlyList<TmdbSearchResult> results) => _searchResults = results;

  public void SetFindResult(TmdbSearchResult? result) => _findResult = result;

  public void SetDetails(TmdbMediaDetails? details) => _details = details;

  public void Reset()
  {
    _searchResults = [];
    _findResult = null;
    _details = null;
  }

  public Task<IReadOnlyList<TmdbSearchResult>> SearchMoviesAsync(
    string query,
    CancellationToken cancellationToken = default
  ) => Task.FromResult(_searchResults);

  public Task<TmdbSearchResult?> FindMovieByImdbIdAsync(
    string imdbId,
    CancellationToken cancellationToken = default
  ) => Task.FromResult(_findResult);

  public Task<TmdbMediaDetails?> GetMovieDetailsAsync(
    int tmdbId,
    CancellationToken cancellationToken = default
  ) => Task.FromResult(_details);

  public Task<string?> GetMovieImdbIdAsync(
    int tmdbId,
    CancellationToken cancellationToken = default
  ) => Task.FromResult<string?>(null);

  public Uri? BuildPosterUrl(string? posterPath, string size = "w500") =>
    posterPath is null ? null : new Uri($"https://image.tmdb.org/t/p/{size}{posterPath}");

  public Task<TmdbMediaDetails?> GetTvShowDetailsAsync(
    int tmdbId,
    CancellationToken cancellationToken = default
  ) => Task.FromResult<TmdbMediaDetails?>(null);

  public Task<string?> GetTvShowNameAsync(
    int tmdbId,
    CancellationToken cancellationToken = default
  ) => Task.FromResult<string?>(null);

  public Task<IReadOnlyList<TmdbSeasonEpisode>> GetSeasonEpisodesAsync(
    int seriesTmdbId,
    int seasonNumber,
    CancellationToken cancellationToken = default
  ) => Task.FromResult<IReadOnlyList<TmdbSeasonEpisode>>(Array.Empty<TmdbSeasonEpisode>());

  public Task<TmdbMediaDetails?> GetTvEpisodeDetailsAsync(
    int seriesTmdbId,
    int seasonNumber,
    int episodeNumber,
    CancellationToken cancellationToken = default
  )
  {
    return Task.FromResult<TmdbMediaDetails?>(null);
  }

  public Task<string?> GetTvShowImdbIdAsync(
    int tmdbId,
    CancellationToken cancellationToken = default
  ) => Task.FromResult<string?>(null);

  public Task<IReadOnlyList<TmdbPersonSearchResult>> SearchPeopleAsync(
    string query,
    CancellationToken cancellationToken = default
  ) => Task.FromResult<IReadOnlyList<TmdbPersonSearchResult>>([]);

  public Task<string?> GetPersonImdbIdAsync(
    int tmdbPersonId,
    CancellationToken cancellationToken = default
  ) => Task.FromResult<string?>(null);

  public Task<TmdbFindResult?> FindByImdbIdAsync(
    string imdbId,
    CancellationToken cancellationToken = default
  ) => Task.FromResult<TmdbFindResult?>(null);

  public Task<TmdbSearchPagedResult> SearchMoviesAsync(
    string query,
    int page = 1,
    CancellationToken cancellationToken = default
  ) =>
    Task.FromResult(
      new TmdbSearchPagedResult
      {
        Results = _searchResults,
        TotalResults = _searchResults.Count,
        TotalPages = 1,
        Page = page,
      }
    );

  public Task<TmdbPersonProfile?> FindPersonByImdbIdAsync(
    string imdbId,
    CancellationToken cancellationToken = default
  ) => Task.FromResult<TmdbPersonProfile?>(null);

  public Task<TmdbPersonProfile?> GetPersonProfileAsync(
    int tmdbPersonId,
    CancellationToken cancellationToken = default
  ) => Task.FromResult<TmdbPersonProfile?>(null);

  public Task<IReadOnlyList<TmdbPersonCredit>> GetPersonCombinedCreditsAsync(
    int tmdbPersonId,
    CancellationToken cancellationToken = default
  ) => Task.FromResult<IReadOnlyList<TmdbPersonCredit>>([]);

  public Task<TmdbSearchPagedResult> SearchTvShowsAsync(
    string query,
    int page = 1,
    CancellationToken cancellationToken = default
  ) =>
    Task.FromResult(
      new TmdbSearchPagedResult
      {
        Results = _searchResults,
        TotalResults = _searchResults.Count,
        TotalPages = 1,
        Page = page,
      }
    );

  public Task<IReadOnlyList<TmdbTvSeason>> GetTvSeasonsAsync(
    int seriesTmdbId,
    CancellationToken cancellationToken = default
  ) => Task.FromResult<IReadOnlyList<TmdbTvSeason>>([]);
}
