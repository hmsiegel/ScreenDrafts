using ScreenDrafts.Common.Application.Caching;

namespace ScreenDrafts.Modules.Integrations.Features.People.SearchImdbPeople;

// ── Handler ───────────────────────────────────────────────────────────────────

// Asks TV-API first. When it keeps failing, falls back to TMDb.
internal sealed partial class SearchImdbPeopleCommandHandler(
  IImdbService imdbService,
  ITmdbService tmdbService,
  ICacheService cacheService,
  ILogger<SearchImdbPeopleCommandHandler> logger
) : ICommandHandler<SearchImdbPeopleCommand, SearchImdbPeopleResponse>
{
  private const int MaxRetries = 3;
  private const string TvApiDownKey = "integrations:tv-api:person-search-down";

  private static readonly TimeSpan AttemptTimeout = TimeSpan.FromSeconds(6);
  private static readonly TimeSpan RetryDelay = TimeSpan.FromMilliseconds(500);

  // After every attempt fails, go straight to TMDb for this long. The picker searches as
  // the user types, so retrying a dead service on each search would stall every one.
  private static readonly TimeSpan TvApiCooldown = TimeSpan.FromMinutes(5);

  private readonly IImdbService _imdbService = imdbService;
  private readonly ITmdbService _tmdbService = tmdbService;
  private readonly ICacheService _cacheService = cacheService;
  private readonly ILogger<SearchImdbPeopleCommandHandler> _logger = logger;

  public async Task<Result<SearchImdbPeopleResponse>> Handle(
    SearchImdbPeopleCommand request,
    CancellationToken cancellationToken
  )
  {
    if (string.IsNullOrWhiteSpace(request.Query))
    {
      return Result.Failure<SearchImdbPeopleResponse>(MovieErrors.SearchQueryRequired);
    }

    var tvApiError = "TV-API is unavailable.";

    if (!await _cacheService.GetAsync<bool>(TvApiDownKey, cancellationToken))
    {
      for (var attempt = 1; attempt <= MaxRetries + 1; attempt++)
      {
        var (results, error) = await SearchTvApiAsync(request.Query, cancellationToken);

        if (results is not null)
        {
          return Respond(results);
        }

        tvApiError = error!;
        LogTvApiFailed(_logger, attempt, MaxRetries + 1, tvApiError);

        if (attempt <= MaxRetries)
        {
          await Task.Delay(RetryDelay, cancellationToken);
        }
      }

      await _cacheService.SetAsync(TvApiDownKey, true, TvApiCooldown, cancellationToken);
    }

    try
    {
      var people = await _tmdbService.SearchPeopleAsync(request.Query, cancellationToken);

      return Respond(
        people.Select(p => new ImdbPersonSearchResult
        {
          ImdbId = p.ImdbId,
          Name = p.Name,
          Description = p.Department,
          PhotoUrl = p.PhotoUrl,
        })
      );
    }
    catch (Exception ex)
      when (ex is HttpRequestException or TaskCanceledException or JsonException
        && !cancellationToken.IsCancellationRequested
      )
    {
      LogTmdbFailed(_logger, ex);
      return Result.Failure<SearchImdbPeopleResponse>(MovieErrors.ImdbSearchFailed(tvApiError));
    }
  }

  private async Task<(
    IEnumerable<ImdbPersonSearchResult>? Results,
    string? Error
  )> SearchTvApiAsync(string query, CancellationToken cancellationToken)
  {
    try
    {
      // IMDbApiLib takes no cancellation token, so bound the wait here.
      var data = await _imdbService
        .SearchByName(query)
        .WaitAsync(AttemptTimeout, cancellationToken);

      if (data is null)
      {
        return (null, "TV-API returned nothing.");
      }

      // TV-API reports "busy", a bad key or an exhausted quota as an HTTP 200
      // with ErrorMessage set and no results.
      if (!string.IsNullOrEmpty(data.ErrorMessage))
      {
        return (null, data.ErrorMessage);
      }

      return (
        (data.Items ?? []).Select(r => new ImdbPersonSearchResult
        {
          ImdbId = r.IMDbId,
          Name = r.Name,
          Description = r.Professions,
          PhotoUrl = r.Image,
        }),
        null
      );
    }
#pragma warning disable CA1031 // Any TV-API failure must fall through to TMDb.
    catch (Exception ex) when (!cancellationToken.IsCancellationRequested)
#pragma warning restore CA1031
    {
      return (null, ex.Message);
    }
  }

  private static Result<SearchImdbPeopleResponse> Respond(
    IEnumerable<ImdbPersonSearchResult> results
  ) =>
    Result.Success(
      new SearchImdbPeopleResponse { Results = results.ToList().AsReadOnly() }
    );

  [LoggerMessage(
    Level = LogLevel.Warning,
    Message = "TV-API person search failed (attempt {Attempt} of {Attempts}): {Error}"
  )]
  private static partial void LogTvApiFailed(
    ILogger logger,
    int attempt,
    int attempts,
    string error
  );

  [LoggerMessage(Level = LogLevel.Error, Message = "TMDb person search failed after TV-API did.")]
  private static partial void LogTmdbFailed(ILogger logger, Exception exception);
}
