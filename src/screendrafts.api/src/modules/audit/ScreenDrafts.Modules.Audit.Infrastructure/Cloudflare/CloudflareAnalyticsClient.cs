using System.Text.RegularExpressions;
using ScreenDrafts.Common.Abstractions.Results;
using ScreenDrafts.Modules.Audit.Domain.Insights;

namespace ScreenDrafts.Modules.Audit.Infrastructure.Cloudflare;

/// <summary>
/// Reads page-request analytics from Cloudflare's GraphQL Analytics API (httpRequestsAdaptiveGroups).
/// Adaptive datasets are sampled, so counts are estimates. Only HTML responses count, which keeps
/// images, scripts and API calls out of the numbers.
/// </summary>
internal sealed partial class CloudflareAnalyticsClient : IEdgeAnalyticsClient, IDisposable
{
  private const int MaxParallelRequests = 5;
  private const int RowLimit = 5000;

  private readonly HttpClient _httpClient;
  private readonly CloudflareOptions _options;
  private readonly ILogger<CloudflareAnalyticsClient> _logger;

  public CloudflareAnalyticsClient(
    IOptions<CloudflareOptions> options,
    ILogger<CloudflareAnalyticsClient> logger
  )
  {
    ArgumentNullException.ThrowIfNull(options);

    _options = options.Value;
    _logger = logger;
    _httpClient = new HttpClient
    {
#pragma warning disable S1075 // Cloudflare's API host is fixed.
      BaseAddress = new Uri("https://api.cloudflare.com/"),
#pragma warning restore S1075
      Timeout = TimeSpan.FromSeconds(20),
    };
  }

  public async Task<Result<IReadOnlyList<EdgeDailyGroup>>> GetDailyGroupsAsync(
    DateTime firstDayUtc,
    DateTime lastDayUtc,
    CancellationToken cancellationToken = default
  )
  {
    if (!IsConfigured())
    {
      return Result.Failure<IReadOnlyList<EdgeDailyGroup>>(EdgeAnalyticsErrors.NotConfigured);
    }

    var first = firstDayUtc.Date;
    var dayCount = (lastDayUtc.Date - first).Days + 1;
    var days = Enumerable.Range(0, dayCount).Select(i => first.AddDays(i)).ToList();

    using var gate = new SemaphoreSlim(MaxParallelRequests);
    var results = await Task.WhenAll(
      days.Select(day => FetchDayAsync(day, gate, cancellationToken))
    );

    var failed = results.FirstOrDefault(r => r.IsFailure);
    if (failed is not null)
    {
      return Result.Failure<IReadOnlyList<EdgeDailyGroup>>(failed.Errors);
    }

    IReadOnlyList<EdgeDailyGroup> all = [.. results.SelectMany(r => r.Value)];
    return Result.Success(all);
  }

  public async Task<Result<IReadOnlyList<EdgePathGroup>>> GetTopPathsAsync(
    DateTime firstDayUtc,
    DateTime lastDayUtc,
    int limit,
    CancellationToken cancellationToken = default
  )
  {
    if (!IsConfigured())
    {
      return Result.Failure<IReadOnlyList<EdgePathGroup>>(EdgeAnalyticsErrors.NotConfigured);
    }

    var query = $$"""
      {
        viewer {
          zones(filter: { zoneTag: "{{_options.ZoneId}}" }) {
            httpRequestsAdaptiveGroups(
              limit: {{Math.Clamp(limit, 1, RowLimit)}}
              orderBy: [count_DESC]
              filter: {
                datetime_geq: "{{FormatDay(firstDayUtc.Date)}}"
                datetime_lt: "{{FormatDay(lastDayUtc.Date.AddDays(1))}}"
                requestSource: "eyeball"
                edgeResponseContentTypeName: "html"
                clientRequestHTTPHost_in: [{{HostList()}}]
              }
            ) {
              count
              dimensions { clientRequestPath }
            }
          }
        }
      }
      """;

    return await RunAsync(
      query,
      row =>
      {
        var path = row.GetProperty("dimensions").GetProperty("clientRequestPath").GetString()
          ?? "/";
        return new EdgePathGroup(path, row.GetProperty("count").GetInt64());
      },
      cancellationToken
    );
  }

  public void Dispose() => _httpClient.Dispose();

  private async Task<Result<IReadOnlyList<EdgeDailyGroup>>> FetchDayAsync(
    DateTime day,
    SemaphoreSlim gate,
    CancellationToken cancellationToken
  )
  {
    await gate.WaitAsync(cancellationToken);
    try
    {
      var query = $$"""
        {
          viewer {
            zones(filter: { zoneTag: "{{_options.ZoneId}}" }) {
              httpRequestsAdaptiveGroups(
                limit: {{RowLimit}}
                filter: {
                  datetime_geq: "{{FormatDay(day)}}"
                  datetime_lt: "{{FormatDay(day.AddDays(1))}}"
                  requestSource: "eyeball"
                  edgeResponseContentTypeName: "html"
                  clientRequestHTTPHost_in: [{{HostList()}}]
                }
              ) {
                count
                dimensions { userAgent edgeResponseStatus }
              }
            }
          }
        }
        """;

      return await RunAsync(
        query,
        row =>
        {
          var dimensions = row.GetProperty("dimensions");
          return new EdgeDailyGroup(
            day,
            dimensions.GetProperty("userAgent").GetString() ?? string.Empty,
            dimensions.GetProperty("edgeResponseStatus").GetInt32(),
            row.GetProperty("count").GetInt64()
          );
        },
        cancellationToken
      );
    }
    finally
    {
      gate.Release();
    }
  }

  private async Task<Result<IReadOnlyList<T>>> RunAsync<T>(
    string query,
    Func<JsonElement, T> map,
    CancellationToken cancellationToken
  )
  {
    try
    {
      using var request = new HttpRequestMessage(HttpMethod.Post, "client/v4/graphql");
      request.Headers.Authorization = new AuthenticationHeaderValue(
        "Bearer",
        _options.ApiToken.Trim()
      );
      request.Content = new StringContent(
        System.Text.Json.JsonSerializer.Serialize(new { query }),
        Encoding.UTF8,
        "application/json"
      );

      using var response = await _httpClient.SendAsync(request, cancellationToken);
      var body = await response.Content.ReadAsStringAsync(cancellationToken);

      if (!response.IsSuccessStatusCode)
      {
        return Fail<T>($"HTTP {(int)response.StatusCode}");
      }

      using var document = JsonDocument.Parse(body);
      var root = document.RootElement;

      if (
        root.TryGetProperty("errors", out var errors)
        && errors.ValueKind == JsonValueKind.Array
        && errors.GetArrayLength() > 0
      )
      {
        var message = errors[0].TryGetProperty("message", out var m) ? m.GetString() : null;
        return Fail<T>(message ?? "unknown GraphQL error");
      }

      var zones = root.GetProperty("data").GetProperty("viewer").GetProperty("zones");
      if (zones.GetArrayLength() == 0)
      {
        return Fail<T>("no zone returned; check ZoneId and the token's zone access");
      }

      IReadOnlyList<T> items =
      [
        .. zones[0].GetProperty("httpRequestsAdaptiveGroups").EnumerateArray().Select(map),
      ];
      return Result.Success(items);
    }
    catch (HttpRequestException ex)
    {
      return Fail<T>(ex.Message);
    }
    catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
    {
      return Fail<T>("timed out");
    }
    catch (Exception ex)
      when (ex
          is System.Text.Json.JsonException
            or KeyNotFoundException
            or InvalidOperationException
      )
    {
      return Fail<T>($"unexpected response shape ({ex.Message})");
    }
  }

  private Result<IReadOnlyList<T>> Fail<T>(string reason)
  {
    LogRequestFailed(_logger, reason);
    return Result.Failure<IReadOnlyList<T>>(EdgeAnalyticsErrors.RequestFailed(reason));
  }

  private bool IsConfigured() =>
    !string.IsNullOrWhiteSpace(_options.ApiToken)
    && IdPattern().IsMatch(_options.ZoneId)
    && _options.Hosts.Length > 0
    && _options.Hosts.All(host => HostPattern().IsMatch(host));

  // Hosts come from trusted config, but they are pasted into the query text, so they must be plain hostnames.
  private string HostList() => string.Join(", ", _options.Hosts.Select(host => $"\"{host}\""));

  private static string FormatDay(DateTime day) =>
    day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + "T00:00:00Z";

  [GeneratedRegex("^[A-Za-z0-9]+$")]
  private static partial Regex IdPattern();

  [GeneratedRegex("^[A-Za-z0-9.-]+$")]
  private static partial Regex HostPattern();

  [LoggerMessage(
    EventId = 1,
    Level = LogLevel.Warning,
    Message = "[Audit] Cloudflare analytics request failed: {Reason}"
  )]
  private static partial void LogRequestFailed(ILogger logger, string reason);
}
