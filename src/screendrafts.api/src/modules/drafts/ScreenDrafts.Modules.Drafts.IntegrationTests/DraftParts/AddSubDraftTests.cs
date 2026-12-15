namespace ScreenDrafts.Modules.Drafts.IntegrationTests.DraftParts;

public sealed class AddSubDraftTests(DraftsIntegrationTestWebAppFactory factory)
  : DraftsIntegrationTest(factory)
{
  // -------------------------------------------------------------------------
  // Happy path
  // -------------------------------------------------------------------------

  [Fact]
  public async Task AddSubDraft_WithValidData_ShouldSucceedAsync()
  {
    // Arrange
    var draftPartPublicId = await SetupSpeedDraftPartAsync();

    var command = new AddSubDraftCommand { DraftPartPublicId = draftPartPublicId, Index = 0 };

    // Act
    var result = await Sender.Send(command, TestContext.Current.CancellationToken);

    // Assert
    result.IsSuccess.Should().BeTrue();
    result.Value.Should().NotBeNullOrEmpty();
  }

  [Fact]
  public async Task AddSubDraft_ShouldPersistSubDraftInDatabaseAsync()
  {
    // Arrange
    var draftPartPublicId = await SetupSpeedDraftPartAsync();

    var command = new AddSubDraftCommand { DraftPartPublicId = draftPartPublicId, Index = 0 };

    // Act
    var result = await Sender.Send(command, TestContext.Current.CancellationToken);

    // Assert
    var subDraftPublicId = result.Value;
    var draftPart = await DbContext
      .DraftParts.Include("_subDrafts")
      .FirstAsync(dp => dp.PublicId == draftPartPublicId, TestContext.Current.CancellationToken);

    draftPart.SubDrafts.Should().ContainSingle();
    draftPart.SubDrafts.First().PublicId.Should().Be(subDraftPublicId);
    draftPart.SubDrafts.First().Index.Should().Be(0);
    draftPart.SubDrafts.First().Status.Should().Be(SubDraftStatus.Pending);
  }

  [Fact]
  public async Task AddSubDraft_WithMultipleIndices_ShouldPersistAllAsync()
  {
    // Arrange
    var draftPartPublicId = await SetupSpeedDraftPartAsync();

    // Act
    await Sender.Send(
      new AddSubDraftCommand { DraftPartPublicId = draftPartPublicId, Index = 0 },
      TestContext.Current.CancellationToken
    );
    await Sender.Send(
      new AddSubDraftCommand { DraftPartPublicId = draftPartPublicId, Index = 1 },
      TestContext.Current.CancellationToken
    );
    var result = await Sender.Send(
      new AddSubDraftCommand { DraftPartPublicId = draftPartPublicId, Index = 2 },
      TestContext.Current.CancellationToken
    );

    // Assert
    result.IsSuccess.Should().BeTrue();

    var draftPart = await DbContext
      .DraftParts.Include("_subDrafts")
      .AsNoTracking()
      .FirstAsync(dp => dp.PublicId == draftPartPublicId, TestContext.Current.CancellationToken);

    draftPart.SubDrafts.Should().HaveCount(3);
  }

  // -------------------------------------------------------------------------
  // Guard — draft part not found
  // -------------------------------------------------------------------------

  [Fact]
  public async Task AddSubDraft_WithNonExistentDraftPart_ShouldFailAsync()
  {
    // Arrange
    var command = new AddSubDraftCommand
    {
      DraftPartPublicId = Faker.Random.AlphaNumeric(10),
      Index = 0,
    };

    // Act
    var result = await Sender.Send(command, TestContext.Current.CancellationToken);

    // Assert
    result.IsFailure.Should().BeTrue();
  }

  // -------------------------------------------------------------------------
  // Guard — non-SpeedDraft part
  // -------------------------------------------------------------------------

  [Fact]
  public async Task AddSubDraft_OnStandardDraftPart_ShouldFailAsync()
  {
    // Arrange
    var draftPartPublicId = await SetupStandardDraftPartAsync();

    var command = new AddSubDraftCommand { DraftPartPublicId = draftPartPublicId, Index = 0 };

    // Act
    var result = await Sender.Send(command, TestContext.Current.CancellationToken);

    // Assert
    result.IsFailure.Should().BeTrue();
  }

  // -------------------------------------------------------------------------
  // Guard — duplicate index
  // -------------------------------------------------------------------------

  [Fact]
  public async Task AddSubDraft_WithDuplicateIndex_ShouldFailAsync()
  {
    // Arrange
    var draftPartPublicId = await SetupSpeedDraftPartAsync();
    await Sender.Send(
      new AddSubDraftCommand { DraftPartPublicId = draftPartPublicId, Index = 0 },
      TestContext.Current.CancellationToken
    );

    var command = new AddSubDraftCommand { DraftPartPublicId = draftPartPublicId, Index = 0 };

    // Act
    var result = await Sender.Send(command, TestContext.Current.CancellationToken);

    // Assert
    result.IsFailure.Should().BeTrue();
  }

  // -------------------------------------------------------------------------
  // Helpers
  // -------------------------------------------------------------------------

  private async Task<string> SetupSpeedDraftPartAsync()
  {
    var seriesId = await CreateSeriesAsync();
    var draftPublicId = await CreateSpeedDraftAsync(seriesId);
    var draftPartPublicId = await GetFirstDraftPartPublicIdAsync(draftPublicId);
    await AddTwoParticipantsAsync(draftPartPublicId);
    return draftPartPublicId;
  }

  private async Task AddTwoParticipantsAsync(string draftPartPublicId)
  {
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
  }

  private async Task<string> SetupStandardDraftPartAsync()
  {
    var seriesId = await CreateSeriesAsync();
    var draftPublicId = await CreateStandardDraftAsync(seriesId);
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
        DefaultDraftType = DraftType.SpeedDraft.Value,
      },
      TestContext.Current.CancellationToken
    );
    return result.Value;
  }

  private async Task<string> CreateSpeedDraftAsync(string seriesId)
  {
    var draftResult = await Sender.Send(
      new CreateDraftCommand
      {
        Title = Faker.Company.CompanyName(),
        DraftType = DraftType.SpeedDraft.Value,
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

  private async Task<string> CreateStandardDraftAsync(string seriesId)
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
