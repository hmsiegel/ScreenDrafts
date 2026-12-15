namespace ScreenDrafts.Modules.Drafts.IntegrationTests.DraftParts;

public sealed class ApplyCommissionerOverrideTests(DraftsIntegrationTestWebAppFactory factory)
  : DraftsIntegrationTest(factory)
{
  // -------------------------------------------------------------------------
  // Happy path
  // -------------------------------------------------------------------------

  [Fact]
  public async Task ApplyCommissionerOverride_WithValidData_ShouldSucceedAsync()
  {
    // Arrange
    var (draftPartPublicId, drafter1PublicId, _) = await SetupStartedDraftPartAsync();
    await PlayPickAsync(draftPartPublicId, drafter1PublicId, position: 1, playOrder: 1);

    var command = new ApplyCommissionerOverrideCommand
    {
      DraftPartId = draftPartPublicId,
      PlayOrder = 1,
    };

    // Act
    var result = await Sender.Send(command, TestContext.Current.CancellationToken);

    // Assert
    result.Should().NotBeNull();
    result.IsSuccess.Should().BeTrue();
  }

  [Fact]
  public async Task ApplyCommissionerOverride_ShouldPersistOverrideInDatabaseAsync()
  {
    // Arrange
    var (draftPartPublicId, drafter1PublicId, _) = await SetupStartedDraftPartAsync();
    await PlayPickAsync(draftPartPublicId, drafter1PublicId, position: 1, playOrder: 1);

    var command = new ApplyCommissionerOverrideCommand
    {
      DraftPartId = draftPartPublicId,
      PlayOrder = 1,
    };

    // Act
    await Sender.Send(command, TestContext.Current.CancellationToken);

    // Assert
    var pick = await DbContext
      .Picks.Include(p => p.CommissionerOverride)
      .FirstAsync(
        p => p.PlayOrder == 1 && p.DraftPart.PublicId == draftPartPublicId,
        TestContext.Current.CancellationToken
      );

    pick.CommissionerOverride.Should().NotBeNull();
    pick.IsCommissionerOverridden.Should().BeTrue();
  }

  // -------------------------------------------------------------------------
  // Guard — draft part not found
  // -------------------------------------------------------------------------

  [Fact]
  public async Task ApplyCommissionerOverride_WithNonExistentDraftPart_ShouldFailAsync()
  {
    // Arrange
    var command = new ApplyCommissionerOverrideCommand
    {
      DraftPartId = Faker.Random.AlphaNumeric(10),
      PlayOrder = 1,
    };

    // Act
    var result = await Sender.Send(command, TestContext.Current.CancellationToken);

    // Assert
    result.IsFailure.Should().BeTrue();
  }

  // -------------------------------------------------------------------------
  // Guard — pick not found
  // -------------------------------------------------------------------------

  [Fact]
  public async Task ApplyCommissionerOverride_WithNonExistentPlayOrder_ShouldFailAsync()
  {
    // Arrange
    var (draftPartPublicId, drafter1PublicId, _) = await SetupStartedDraftPartAsync();
    await PlayPickAsync(draftPartPublicId, drafter1PublicId, position: 1, playOrder: 1);

    var command = new ApplyCommissionerOverrideCommand
    {
      DraftPartId = draftPartPublicId,
      PlayOrder = 999,
    };

    // Act
    var result = await Sender.Send(command, TestContext.Current.CancellationToken);

    // Assert
    result.IsFailure.Should().BeTrue();
  }

  // -------------------------------------------------------------------------
  // Guard — override already applied
  // -------------------------------------------------------------------------

  [Fact]
  public async Task ApplyCommissionerOverride_WhenAlreadyOverridden_ShouldFailAsync()
  {
    // Arrange
    var (draftPartPublicId, drafter1PublicId, _) = await SetupStartedDraftPartAsync();
    await PlayPickAsync(draftPartPublicId, drafter1PublicId, position: 1, playOrder: 1);

    // First override — should succeed
    await Sender.Send(
      new ApplyCommissionerOverrideCommand { DraftPartId = draftPartPublicId, PlayOrder = 1 },
      TestContext.Current.CancellationToken
    );

    // Second override on the same pick — should fail
    var command = new ApplyCommissionerOverrideCommand
    {
      DraftPartId = draftPartPublicId,
      PlayOrder = 1,
    };

    // Act
    var result = await Sender.Send(command, TestContext.Current.CancellationToken);

    // Assert
    result.IsFailure.Should().BeTrue();
  }

  // -------------------------------------------------------------------------
  // Helpers
  // -------------------------------------------------------------------------

  private async Task<(
    string DraftPartPublicId,
    string Drafter1PublicId,
    string Drafter2PublicId
  )> SetupStartedDraftPartAsync()
  {
    var seriesId = await CreateSeriesAsync();
    var draftPublicId = await CreateDraftAsync(seriesId);
    var draftPartInternalId = await GetFirstDraftPartIdAsync(draftPublicId);

    var draftPart = await DbContext.DraftParts.FirstAsync(
      dp => dp.Id == DraftPartId.Create(draftPartInternalId),
      TestContext.Current.CancellationToken
    );
    var draftPartPublicId = draftPart.PublicId;

    var peopleFactory = new PeopleFactory(Sender, Faker);

    var person1Id = await peopleFactory.CreateAndSavePersonAsync();
    var drafter1PublicId = (
      await Sender.Send(new CreateDrafterCommand(person1Id), TestContext.Current.CancellationToken)
    ).Value;
    await Sender.Send(
      new AddParticipantToDraftPartCommand
      {
        DraftPartId = draftPartPublicId,
        ParticipantPublicId = drafter1PublicId,
        ParticipantKind = ParticipantKind.Drafter,
      },
      TestContext.Current.CancellationToken
    );

    var person2Id = await peopleFactory.CreateAndSavePersonAsync();
    var drafter2PublicId = (
      await Sender.Send(new CreateDrafterCommand(person2Id), TestContext.Current.CancellationToken)
    ).Value;
    await Sender.Send(
      new AddParticipantToDraftPartCommand
      {
        DraftPartId = draftPartPublicId,
        ParticipantPublicId = drafter2PublicId,
        ParticipantKind = ParticipantKind.Drafter,
      },
      TestContext.Current.CancellationToken
    );

    var hostPersonId = await peopleFactory.CreateAndSavePersonAsync();
    var hostPublicId = (
      await Sender.Send(
        new CreateHostCommand { PersonPublicId = hostPersonId },
        TestContext.Current.CancellationToken
      )
    ).Value;
    await Sender.Send(
      new AddHostToDraftPartCommand
      {
        DraftPartId = draftPartPublicId,
        HostPublicId = hostPublicId,
        HostRole = HostRole.Primary,
      },
      TestContext.Current.CancellationToken
    );

    await Sender.Send(
      new SetDraftPartStatusCommand
      {
        DraftPublicId = draftPublicId,
        PartIndex = 1,
        Action = DraftPartStatusAction.Start,
      },
      TestContext.Current.CancellationToken
    );

    return (draftPartPublicId, drafter1PublicId, drafter2PublicId);
  }

  private async Task PlayPickAsync(
    string draftPartPublicId,
    string drafterPublicId,
    int position,
    int playOrder
  )
  {
    var movie = Movie
      .Create(
        Faker.Company.CompanyName(),
        $"m_{Faker.Random.AlphaNumeric(21)}",
        MediaType.Movie,
        Guid.NewGuid()
      )
      .Value;
    DbContext.Movies.Add(movie);
    await DbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

    await Sender.Send(
      new PlayPickCommand
      {
        DraftPartId = draftPartPublicId,
        Position = position,
        PlayOrder = playOrder,
        ParticipantPublicId = drafterPublicId,
        ParticipantKind = ParticipantKind.Drafter,
        MoviePublicId = movie.PublicId,
      },
      TestContext.Current.CancellationToken
    );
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
