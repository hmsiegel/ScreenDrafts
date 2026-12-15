using ScreenDrafts.Modules.Audit.Features.Insights.GetActivityInsights;

namespace ScreenDrafts.Modules.Audit.IntegrationTests.Insights;

public sealed class GetActivityInsightsTests(AuditIntegrationTestWebAppFactory factory)
  : AuditIntegrationTest(factory)
{
  [Fact]
  public async Task Handle_CountsDistinctActiveUsersAndAnonymousCallsAsync()
  {
    // Arrange
    var at = NoonUtc(daysAgo: 1);
    await WriteHttpLogAsync(Http("user-a", "Drafts.GetDraft", "/drafts/d_1", at, 200, 40));
    await WriteHttpLogAsync(Http("user-a", "Drafts.GetDraft", "/drafts/d_2", at, 200, 60));
    await WriteHttpLogAsync(Http("user-b", "Drafts.GetDraft", "/drafts/d_1", at, 500, 80));
    await WriteHttpLogAsync(Http(null, "Movies.Search", "/movies/search", at, 200, 20));
    await WriteHttpLogAsync(Http(null, "Movies.Search", "/movies/search", at, 200, 20));

    // Act
    var result = await Sender.Send(
      new GetActivityInsightsQuery(7),
      TestContext.Current.CancellationToken
    );

    // Assert
    result.IsSuccess.Should().BeTrue();
    var day = result.Value.Days.Single(d => d.Date == DateOnly.FromDateTime(at.UtcDateTime));
    day.ActiveUsers.Should().Be(2);
    day.Requests.Should().Be(3);
    day.AnonymousRequests.Should().Be(2);
  }

  [Fact]
  public async Task Handle_ExcludesTheDashboardsOwnCallsAsync()
  {
    // Arrange
    var at = NoonUtc(daysAgo: 1);
    await WriteHttpLogAsync(
      Http("user-a", "Audit.GetSignupInsights", "/audit/insights/signups", at, 200, 30)
    );

    // Act
    var result = await Sender.Send(
      new GetActivityInsightsQuery(7),
      TestContext.Current.CancellationToken
    );

    // Assert
    result.Value.Days.Sum(d => d.Requests).Should().Be(0);
    result.Value.TopEndpoints.Should().BeEmpty();
  }

  [Fact]
  public async Task Handle_ReturnsBusiestSignedInEndpointsWithServerErrorsAsync()
  {
    // Arrange
    var at = NoonUtc(daysAgo: 1);
    await WriteHttpLogAsync(Http("user-a", "Drafts.GetDraft", "/drafts/d_1", at, 200, 40));
    await WriteHttpLogAsync(Http("user-a", "Drafts.GetDraft", "/drafts/d_1", at, 500, 40));
    await WriteHttpLogAsync(Http("user-a", "Predictions.Submit", "/predictions", at, 200, 10));
    await WriteHttpLogAsync(Http(null, "Movies.Search", "/movies/search", at, 200, 10));

    // Act
    var result = await Sender.Send(
      new GetActivityInsightsQuery(7),
      TestContext.Current.CancellationToken
    );

    // Assert
    result.Value.TopEndpoints.Should().HaveCount(2);
    result.Value.TopEndpoints[0].EndpointName.Should().Be("Drafts.GetDraft");
    result.Value.TopEndpoints[0].Requests.Should().Be(2);
    result.Value.TopEndpoints[0].ServerErrors.Should().Be(1);
  }

  [Fact]
  public async Task Handle_ShortensIntegrationEventNamesAsync()
  {
    // Arrange
    await WriteDomainEventLogAsync(
      new DomainEventAuditLog(
        Id: Guid.NewGuid(),
        OccurredOnUtc: NoonUtc(daysAgo: 1),
        EventType: "ScreenDrafts.Modules.Drafts.IntegrationEvents.DraftCompletedIntegrationEvent",
        SourceModule: "Drafts",
        ActorId: null,
        EntityId: null,
        Payload: "{}"
      )
    );

    // Act
    var result = await Sender.Send(
      new GetActivityInsightsQuery(7),
      TestContext.Current.CancellationToken
    );

    // Assert
    result.Value.TopEvents.Should().ContainSingle();
    result.Value.TopEvents[0].EventType.Should().Be("DraftCompleted");
    result.Value.TopEvents[0].Total.Should().Be(1);
  }

  [Theory]
  [InlineData(
    "ScreenDrafts.Modules.Drafts.IntegrationEvents.DraftCompletedIntegrationEvent",
    "DraftCompleted"
  )]
  [InlineData("ScreenDrafts.Modules.Users.IntegrationEvents.UserRegistered", "UserRegistered")]
  [InlineData("IntegrationEvent", "IntegrationEvent")]
  [InlineData("Plain", "Plain")]
  public void ShortEventName_StripsNamespaceAndSuffix(string fullName, string expected)
  {
    GetActivityInsightsQueryHandler.ShortEventName(fullName).Should().Be(expected);
  }

  private static DateTimeOffset NoonUtc(int daysAgo) =>
    new(DateTime.UtcNow.Date.AddDays(-daysAgo).AddHours(12), TimeSpan.Zero);

  private static HttpAuditLog Http(
    string? actorId,
    string endpointName,
    string route,
    DateTimeOffset at,
    int statusCode,
    int durationMs
  ) =>
    new(
      Id: Guid.NewGuid(),
      CorrelationId: Guid.NewGuid(),
      OccurredOnUtc: at,
      ActorId: actorId,
      EndpointName: endpointName,
      HttpMethod: "GET",
      Route: route,
      StatusCode: statusCode,
      DurationMs: durationMs,
      RequestBody: null,
      ResponseBody: null,
      IpAddress: "127.0.0.1"
    );
}
