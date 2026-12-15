namespace ScreenDrafts.Modules.Drafts.IntegrationTests.DraftParts;

public sealed class AddHostToDraftPartTests(DraftsIntegrationTestWebAppFactory factory)
  : DraftsIntegrationTest(factory)
{
  // -------------------------------------------------------------------------
  // Happy path
  // -------------------------------------------------------------------------

  [Fact]
  public async Task AddHostToDraftPart_WithValidPrimaryHost_ShouldSucceedAsync()
  {
    // Arrange
    var draftPartPublicId = await CreateDraftPartAsync();
    var peopleFactory = new PeopleFactory(Sender, Faker);
    var personId = await peopleFactory.CreateAndSavePersonAsync();
    var hostPublicId = (
      await Sender.Send(
        new CreateHostCommand { PersonPublicId = personId },
        TestContext.Current.CancellationToken
      )
    ).Value;

    var command = new AddHostToDraftPartCommand
    {
      DraftPartId = draftPartPublicId,
      HostPublicId = hostPublicId,
      HostRole = HostRole.Primary,
    };

    // Act
    var result = await Sender.Send(command, TestContext.Current.CancellationToken);

    // Assert
    result.Should().NotBeNull();
    result.IsSuccess.Should().BeTrue();
  }

  [Fact]
  public async Task AddHostToDraftPart_ShouldPersistHostInDatabaseAsync()
  {
    // Arrange
    var draftPartPublicId = await CreateDraftPartAsync();
    var peopleFactory = new PeopleFactory(Sender, Faker);
    var personId = await peopleFactory.CreateAndSavePersonAsync();
    var hostPublicId = (
      await Sender.Send(
        new CreateHostCommand { PersonPublicId = personId },
        TestContext.Current.CancellationToken
      )
    ).Value;

    var command = new AddHostToDraftPartCommand
    {
      DraftPartId = draftPartPublicId,
      HostPublicId = hostPublicId,
      HostRole = HostRole.Primary,
    };

    // Act
    await Sender.Send(command, TestContext.Current.CancellationToken);

    // Assert
    var draftPart = await DbContext
      .DraftParts.Include("_draftHosts")
      .FirstAsync(dp => dp.PublicId == draftPartPublicId, TestContext.Current.CancellationToken);

    draftPart.DraftHosts.Should().NotBeEmpty();
    draftPart.PrimaryHost.Should().NotBeNull();
  }

  // -------------------------------------------------------------------------
  // Guard — draft part not found
  // -------------------------------------------------------------------------

  [Fact]
  public async Task AddHostToDraftPart_WithNonExistentDraftPart_ShouldFailAsync()
  {
    // Arrange
    var peopleFactory = new PeopleFactory(Sender, Faker);
    var personId = await peopleFactory.CreateAndSavePersonAsync();
    var hostPublicId = (
      await Sender.Send(
        new CreateHostCommand { PersonPublicId = personId },
        TestContext.Current.CancellationToken
      )
    ).Value;

    var command = new AddHostToDraftPartCommand
    {
      DraftPartId = Faker.Random.AlphaNumeric(21),
      HostPublicId = hostPublicId,
      HostRole = HostRole.Primary,
    };

    // Act
    var result = await Sender.Send(command, TestContext.Current.CancellationToken);

    // Assert
    result.IsFailure.Should().BeTrue();
  }

  // -------------------------------------------------------------------------
  // Guard — host not found
  // -------------------------------------------------------------------------

  [Fact]
  public async Task AddHostToDraftPart_WithNonExistentHost_ShouldFailAsync()
  {
    // Arrange
    var draftPartPublicId = await CreateDraftPartAsync();

    var command = new AddHostToDraftPartCommand
    {
      DraftPartId = draftPartPublicId,
      HostPublicId = Faker.Random.AlphaNumeric(10),
      HostRole = HostRole.Primary,
    };

    // Act
    var result = await Sender.Send(command, TestContext.Current.CancellationToken);

    // Assert
    result.IsFailure.Should().BeTrue();
  }

  // -------------------------------------------------------------------------
  // Guard — primary host already set
  // -------------------------------------------------------------------------

  [Fact]
  public async Task AddHostToDraftPart_WhenPrimaryHostAlreadySet_ShouldFailAsync()
  {
    // Arrange — set a primary host, then try to set a different primary host
    var draftPartPublicId = await CreateDraftPartAsync();
    var peopleFactory = new PeopleFactory(Sender, Faker);

    var person1Id = await peopleFactory.CreateAndSavePersonAsync();
    var host1PublicId = (
      await Sender.Send(
        new CreateHostCommand { PersonPublicId = person1Id },
        TestContext.Current.CancellationToken
      )
    ).Value;

    // Set first primary host — should succeed
    await Sender.Send(
      new AddHostToDraftPartCommand
      {
        DraftPartId = draftPartPublicId,
        HostPublicId = host1PublicId,
        HostRole = HostRole.Primary,
      },
      TestContext.Current.CancellationToken
    );

    var person2Id = await peopleFactory.CreateAndSavePersonAsync();
    var host2PublicId = (
      await Sender.Send(
        new CreateHostCommand { PersonPublicId = person2Id },
        TestContext.Current.CancellationToken
      )
    ).Value;

    // Try to set a second (different) primary host — should fail
    var command = new AddHostToDraftPartCommand
    {
      DraftPartId = draftPartPublicId,
      HostPublicId = host2PublicId,
      HostRole = HostRole.Primary,
    };

    // Act
    var result = await Sender.Send(command, TestContext.Current.CancellationToken);

    // Assert
    result.IsFailure.Should().BeTrue();
  }

  // -------------------------------------------------------------------------
  // Helpers
  // -------------------------------------------------------------------------

  private async Task<string> CreateDraftPartAsync()
  {
    var seriesId = await CreateSeriesAsync();
    var draftPublicId = await CreateDraftAsync(seriesId);
    return await GetFirstDraftPartPublicIdAsync(draftPublicId);
  }

  private async Task<string> CreateSeriesAsync()
  {
    var result = await Sender.Send(
      new CreateSeriesCommand
      {
        Name = Faker.Company.CompanyName(),
        Kind = SeriesKind.Regular.Value,
        CanonicalPolicy = CanonicalPolicy.Always.Value,
        ContinuityScope = ContinuityScope.None.Value,
        ContinuityDateRule = ContinuityDateRule.AnyChannelFirstRelease.Value,
        AllowedDraftTypes = (int)DraftTypeMask.All,
        DefaultDraftType = DraftType.Standard.Value,
      },
      TestContext.Current.CancellationToken
    );

    return result.Value;
  }

  private async Task<string> CreateDraftAsync(string seriesId)
  {
    var draftResult = await Sender.Send(
      new CreateDraftCommand
      {
        Title = Faker.Company.CompanyName(),
        DraftType = DraftType.Standard.Value,
        SeriesId = seriesId,
      },
      TestContext.Current.CancellationToken
    );

    var draftPublicId = draftResult.Value;
    await Sender.Send(
      new CreateDraftPartCommand
      {
        DraftPublicId = draftPublicId,
        PartIndex = 1,
        MinimumPosition = 1,
        MaximumPosition = 7,
      },
      TestContext.Current.CancellationToken
    );

    return draftPublicId;
  }
}
