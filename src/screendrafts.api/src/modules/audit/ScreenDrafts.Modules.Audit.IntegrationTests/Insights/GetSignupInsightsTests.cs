using ScreenDrafts.Modules.Audit.Features.Insights.GetSignupInsights;

namespace ScreenDrafts.Modules.Audit.IntegrationTests.Insights;

public sealed class GetSignupInsightsTests(AuditIntegrationTestWebAppFactory factory)
  : AuditIntegrationTest(factory)
{
  [Fact]
  public async Task Handle_CountsSignupsFromRegistrationEventsAndLoginsFromAuthLogsAsync()
  {
    // Arrange
    var at = NoonUtc(daysAgo: 1);
    await WriteDomainEventLogAsync(Registered(at, Guid.NewGuid(), "a@example.com"));
    await WriteDomainEventLogAsync(Registered(at, Guid.NewGuid(), "b@example.com"));
    await WriteAuthLogAsync(Auth("LOGIN", at, """{"username":"a"}"""));
    await WriteAuthLogAsync(Auth("LOGIN", at, """{"username":"b"}"""));
    await WriteAuthLogAsync(Auth("LOGIN_ERROR", at, null));

    // Act
    var result = await Sender.Send(
      new GetSignupInsightsQuery(7),
      TestContext.Current.CancellationToken
    );

    // Assert
    result.IsSuccess.Should().BeTrue();
    var day = result.Value.Days.Single(d => d.Date == DateOnly.FromDateTime(at.UtcDateTime));
    day.Signups.Should().Be(2);
    day.Logins.Should().Be(2);
    day.FailedLogins.Should().Be(1);
    result.Value.TotalSignups.Should().Be(2);
  }

  [Fact]
  public async Task Handle_CountsAUserOnce_WhenTheEventRepeatsAsync()
  {
    // Arrange
    var at = NoonUtc(daysAgo: 1);
    var userId = Guid.NewGuid();
    await WriteDomainEventLogAsync(Registered(at, userId, "a@example.com"));
    await WriteDomainEventLogAsync(Registered(at, userId, "a@example.com"));

    // Act
    var result = await Sender.Send(
      new GetSignupInsightsQuery(7),
      TestContext.Current.CancellationToken
    );

    // Assert
    result.Value.TotalSignups.Should().Be(1);
  }

  [Fact]
  public async Task Handle_ExcludesPlaceholderEmailsAsync()
  {
    // Arrange
    var at = NoonUtc(daysAgo: 1);
    await WriteDomainEventLogAsync(Registered(at, Guid.NewGuid(), "seed@screendrafts.fake"));
    await WriteDomainEventLogAsync(Registered(at, Guid.NewGuid(), "real@example.com"));

    // Act
    var result = await Sender.Send(
      new GetSignupInsightsQuery(7),
      TestContext.Current.CancellationToken
    );

    // Assert
    result.Value.TotalSignups.Should().Be(1);
  }

  [Fact]
  public async Task Handle_ReturnsOneRowPerDay_EvenWithNoEventsAsync()
  {
    // Act
    var result = await Sender.Send(
      new GetSignupInsightsQuery(7),
      TestContext.Current.CancellationToken
    );

    // Assert
    result.Value.Days.Should().HaveCount(7);
    result.Value.TotalSignups.Should().Be(0);
  }

  [Fact]
  public async Task Handle_IgnoresEventsOutsideTheRangeAsync()
  {
    // Arrange
    await WriteDomainEventLogAsync(
      Registered(NoonUtc(daysAgo: 10), Guid.NewGuid(), "old@example.com")
    );

    // Act
    var result = await Sender.Send(
      new GetSignupInsightsQuery(7),
      TestContext.Current.CancellationToken
    );

    // Assert
    result.Value.TotalSignups.Should().Be(0);
  }

  [Fact]
  public async Task Handle_UnsupportedRange_FallsBackToFourteenDaysAsync()
  {
    // Act
    var result = await Sender.Send(
      new GetSignupInsightsQuery(99),
      TestContext.Current.CancellationToken
    );

    // Assert
    result.Value.Days.Should().HaveCount(14);
  }

  private static DateTimeOffset NoonUtc(int daysAgo) =>
    new(DateTime.UtcNow.Date.AddDays(-daysAgo).AddHours(12), TimeSpan.Zero);

  private static DomainEventAuditLog Registered(DateTimeOffset at, Guid userId, string email) =>
    new(
      Guid.NewGuid(),
      at,
      "ScreenDrafts.Modules.Users.IntegrationEvents.UserRegisteredIntegrationEvent",
      "Users",
      null,
      userId.ToString(),
      $$"""{"userId":"{{userId}}","email":"{{email}}"}"""
    );

  private static AuthAuditLog Auth(string eventType, DateTimeOffset at, string? details) =>
    new(Guid.NewGuid(), at, eventType, "user-1", "screendrafts-ui", "127.0.0.1", details);
}
