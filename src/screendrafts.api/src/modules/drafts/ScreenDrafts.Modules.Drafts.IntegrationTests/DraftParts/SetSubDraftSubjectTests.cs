namespace ScreenDrafts.Modules.Drafts.IntegrationTests.DraftParts;

public sealed class SetSubDraftSubjectTests(DraftsIntegrationTestWebAppFactory factory)
  : DraftsIntegrationTest(factory)
{
  // -------------------------------------------------------------------------
  // Happy path
  // -------------------------------------------------------------------------

  [Fact]
  public async Task SetSubDraftSubject_WithValidData_ShouldSucceedAsync()
  {
    // Arrange
    var (draftPartPublicId, subDraftPublicId) = await SetupSpeedDraftPartWithSubDraftAsync();

    var command = new SetSubDraftSubjectCommand
    {
      DraftPartPublicId = draftPartPublicId,
      SubDraftPublicId = subDraftPublicId,
      SubjectKind = SubjectKind.Actor.Value,
      SubjectName = "Tom Hanks",
      SubjectImdbId = "nm0000158",
    };

    // Act
    var result = await Sender.Send(command, TestContext.Current.CancellationToken);

    // Assert
    result.IsSuccess.Should().BeTrue();
  }

  [Fact]
  public async Task SetSubDraftSubject_ShouldPersistSubjectInDatabaseAsync()
  {
    // Arrange
    var (draftPartPublicId, subDraftPublicId) = await SetupSpeedDraftPartWithSubDraftAsync();

    var command = new SetSubDraftSubjectCommand
    {
      DraftPartPublicId = draftPartPublicId,
      SubDraftPublicId = subDraftPublicId,
      SubjectKind = SubjectKind.Director.Value,
      SubjectName = "Christopher Nolan",
      SubjectImdbId = "nm0634240",
    };

    // Act
    await Sender.Send(command, TestContext.Current.CancellationToken);

    // Assert
    var draftPart = await DbContext
      .DraftParts.Include("_subDrafts")
      .AsNoTracking()
      .FirstAsync(dp => dp.PublicId == draftPartPublicId, TestContext.Current.CancellationToken);

    var subDraft = draftPart.SubDrafts.First(s => s.PublicId == subDraftPublicId);
    subDraft.SubjectKind.Should().Be(SubjectKind.Director);
    subDraft.SubjectName.Should().Be("Christopher Nolan");
  }

  // -------------------------------------------------------------------------
  // Guard — draft part not found
  // -------------------------------------------------------------------------

  [Fact]
  public async Task SetSubDraftSubject_WithNonExistentDraftPart_ShouldFailAsync()
  {
    // Arrange
    var command = new SetSubDraftSubjectCommand
    {
      DraftPartPublicId = Faker.Random.AlphaNumeric(10),
      SubDraftPublicId = $"sd_{Faker.Random.AlphaNumeric(21)}",
      SubjectKind = SubjectKind.Actor.Value,
      SubjectName = "Test Actor",
    };

    // Act
    var result = await Sender.Send(command, TestContext.Current.CancellationToken);

    // Assert
    result.IsFailure.Should().BeTrue();
  }

  // -------------------------------------------------------------------------
  // Guard — sub-draft not found
  // -------------------------------------------------------------------------

  [Fact]
  public async Task SetSubDraftSubject_WithNonExistentSubDraft_ShouldFailAsync()
  {
    // Arrange
    var (draftPartPublicId, _) = await SetupSpeedDraftPartWithSubDraftAsync();

    var command = new SetSubDraftSubjectCommand
    {
      DraftPartPublicId = draftPartPublicId,
      SubDraftPublicId = $"sd_{Faker.Random.AlphaNumeric(21)}",
      SubjectKind = SubjectKind.Actor.Value,
      SubjectName = "Test Actor",
    };

    // Act
    var result = await Sender.Send(command, TestContext.Current.CancellationToken);

    // Assert
    result.IsFailure.Should().BeTrue();
  }

  // -------------------------------------------------------------------------
  // Guard — empty subject name
  // -------------------------------------------------------------------------

  [Fact]
  public async Task SetSubDraftSubject_WithEmptySubjectName_ShouldFailAsync()
  {
    // Arrange
    var (draftPartPublicId, subDraftPublicId) = await SetupSpeedDraftPartWithSubDraftAsync();

    var command = new SetSubDraftSubjectCommand
    {
      DraftPartPublicId = draftPartPublicId,
      SubDraftPublicId = subDraftPublicId,
      SubjectKind = SubjectKind.Actor.Value,
      SubjectName = string.Empty,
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
    string SubDraftPublicId
  )> SetupSpeedDraftPartWithSubDraftAsync()
  {
    var seriesId = await CreateSeriesAsync();
    var draftPublicId = await CreateSpeedDraftAsync(seriesId);
    var draftPartPublicId = await GetFirstDraftPartPublicIdAsync(draftPublicId);
    await AddTwoParticipantsAsync(draftPartPublicId);

    var subDraftPublicId = (
      await Sender.Send(
        new AddSubDraftCommand { DraftPartPublicId = draftPartPublicId, Index = 0 },
        TestContext.Current.CancellationToken
      )
    ).Value;

    return (draftPartPublicId, subDraftPublicId);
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
}
