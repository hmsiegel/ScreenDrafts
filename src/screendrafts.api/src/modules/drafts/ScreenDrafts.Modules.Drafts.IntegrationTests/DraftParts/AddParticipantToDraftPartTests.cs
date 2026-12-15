namespace ScreenDrafts.Modules.Drafts.IntegrationTests.DraftParts;

public sealed class AddParticipantToDraftPartTests(DraftsIntegrationTestWebAppFactory factory)
  : DraftsIntegrationTest(factory)
{
  // -------------------------------------------------------------------------
  // Happy path
  // -------------------------------------------------------------------------

  [Fact]
  public async Task AddParticipant_WithValidDrafter_ShouldSucceedAsync()
  {
    // Arrange
    var (_, draftPartPublicId) = await CreateDraftPartAsync();
    var teamFactory = new DrafterTeamFactory(Sender, Faker);
    var drafterPublicId = await teamFactory.CreateAndSaveDrafterAsync();

    var command = new AddParticipantToDraftPartCommand
    {
      DraftPartId = draftPartPublicId,
      ParticipantPublicId = drafterPublicId,
      ParticipantKind = ParticipantKind.Drafter,
    };

    // Act
    var result = await Sender.Send(command, TestContext.Current.CancellationToken);

    // Assert
    result.Should().NotBeNull();
    result.IsSuccess.Should().BeTrue();
  }

  [Fact]
  public async Task AddParticipant_ShouldPersistParticipantInDatabaseAsync()
  {
    // Arrange
    var (draftPartInternalId, draftPartPublicId) = await CreateDraftPartAsync();
    var teamFactory = new DrafterTeamFactory(Sender, Faker);
    var drafterPublicId = await teamFactory.CreateAndSaveDrafterAsync();

    var command = new AddParticipantToDraftPartCommand
    {
      DraftPartId = draftPartPublicId,
      ParticipantPublicId = drafterPublicId,
      ParticipantKind = ParticipantKind.Drafter,
    };

    // Act
    await Sender.Send(command, TestContext.Current.CancellationToken);

    // Assert
    var participantPublicId = await GetFirstParticipantPublicIdAsync(draftPartInternalId);
    participantPublicId.Should().Be(drafterPublicId);
  }

  // -------------------------------------------------------------------------
  // Guard — draft part not found
  // -------------------------------------------------------------------------

  [Fact]
  public async Task AddParticipant_WithNonExistentDraftPart_ShouldFailAsync()
  {
    // Arrange
    var teamFactory = new DrafterTeamFactory(Sender, Faker);
    var drafterPublicId = await teamFactory.CreateAndSaveDrafterAsync();

    var command = new AddParticipantToDraftPartCommand
    {
      DraftPartId = Faker.Random.AlphaNumeric(10),
      ParticipantPublicId = drafterPublicId,
      ParticipantKind = ParticipantKind.Drafter,
    };

    // Act
    var result = await Sender.Send(command, TestContext.Current.CancellationToken);

    // Assert
    result.IsFailure.Should().BeTrue();
  }

  // -------------------------------------------------------------------------
  // Guard — participant not found
  // -------------------------------------------------------------------------

  [Fact]
  public async Task AddParticipant_WithNonExistentDrafter_ShouldFailAsync()
  {
    // Arrange
    var (_, draftPartPublicId) = await CreateDraftPartAsync();

    var command = new AddParticipantToDraftPartCommand
    {
      DraftPartId = draftPartPublicId,
      ParticipantPublicId = Faker.Random.AlphaNumeric(10),
      ParticipantKind = ParticipantKind.Drafter,
    };

    // Act
    var result = await Sender.Send(command, TestContext.Current.CancellationToken);

    // Assert
    result.IsFailure.Should().BeTrue();
  }

  // -------------------------------------------------------------------------
  // Guard — duplicate participant
  // -------------------------------------------------------------------------

  [Fact]
  public async Task AddParticipant_WhenParticipantAlreadyAdded_ShouldFailAsync()
  {
    // Arrange
    var (_, draftPartPublicId) = await CreateDraftPartAsync();
    var teamFactory = new DrafterTeamFactory(Sender, Faker);
    var drafterPublicId = await teamFactory.CreateAndSaveDrafterAsync();

    var command = new AddParticipantToDraftPartCommand
    {
      DraftPartId = draftPartPublicId,
      ParticipantPublicId = drafterPublicId,
      ParticipantKind = ParticipantKind.Drafter,
    };

    // Add once — should succeed
    await Sender.Send(command, TestContext.Current.CancellationToken);

    // Act — add same participant again
    var result = await Sender.Send(command, TestContext.Current.CancellationToken);

    // Assert
    result.IsFailure.Should().BeTrue();
  }

  // -------------------------------------------------------------------------
  // Helpers
  // -------------------------------------------------------------------------

  private async Task<(Guid InternalId, string PublicId)> CreateDraftPartAsync()
  {
    var seriesId = await CreateSeriesAsync();
    var draftPublicId = await CreateDraftAsync(seriesId);
    var internalId = await GetFirstDraftPartIdAsync(draftPublicId);
    var draftPart = await DbContext.DraftParts.FirstAsync(
      dp => dp.Id == DraftPartId.Create(internalId),
      TestContext.Current.CancellationToken
    );
    return (internalId, draftPart.PublicId);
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
