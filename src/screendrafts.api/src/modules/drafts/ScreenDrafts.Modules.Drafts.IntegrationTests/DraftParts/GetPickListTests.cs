using ScreenDrafts.Modules.Drafts.Features.People.LinkUser;

namespace ScreenDrafts.Modules.Drafts.IntegrationTests.DraftParts;

public sealed class GetPickListTests(DraftsIntegrationTestWebAppFactory factory)
  : DraftsIntegrationTest(factory)
{
  // -------------------------------------------------------------------------
  // Empty list
  // -------------------------------------------------------------------------

  [Fact]
  public async Task GetPickList_WithNoPicks_ShouldReturnEmptyListAsync()
  {
    // Arrange
    var (draftPartPublicId, _, _, hostPublicId, _) = await SetupStartedDraftPartAsync();

    // Act
    var result = await Sender.Send(
      new GetPickListQuery { DraftPartId = draftPartPublicId, CallerPublicId = hostPublicId },
      TestContext.Current.CancellationToken
    );

    // Assert
    result.IsSuccess.Should().BeTrue();
    result.Value.Picks.Should().BeEmpty();
  }

  [Fact]
  public async Task GetPickList_WithNonExistentDraftPartId_ShouldReturnEmptyListAsync()
  {
    // Act
    var result = await Sender.Send(
      new GetPickListQuery
      {
        DraftPartId = Faker.Random.AlphaNumeric(12),
        CallerPublicId = Faker.Random.AlphaNumeric(12),
      },
      TestContext.Current.CancellationToken
    );

    // Assert
    result.IsSuccess.Should().BeTrue();
    result.Value.Picks.Should().BeEmpty();
  }

  // -------------------------------------------------------------------------
  // Single pick — response shape
  // -------------------------------------------------------------------------

  [Fact]
  public async Task GetPickList_WithOnePick_ShouldReturnOneItemAsync()
  {
    // Arrange
    var (draftPartPublicId, drafter1PublicId, _, hostPublicId, _) =
      await SetupStartedDraftPartAsync();
    var movie = await CreateMovieAsync();
    await PlayPickAsync(draftPartPublicId, drafter1PublicId, position: 1, playOrder: 1, movie);

    // Act
    var result = await Sender.Send(
      new GetPickListQuery { DraftPartId = draftPartPublicId, CallerPublicId = hostPublicId },
      TestContext.Current.CancellationToken
    );

    // Assert
    result.IsSuccess.Should().BeTrue();
    result.Value.Picks.Should().HaveCount(1);
  }

  [Fact]
  public async Task GetPickList_ShouldPopulatePickFieldsAsync()
  {
    // Arrange
    var (draftPartPublicId, drafter1PublicId, _, hostPublicId, _) =
      await SetupStartedDraftPartAsync();
    var movie = await CreateMovieAsync();
    await PlayPickAsync(draftPartPublicId, drafter1PublicId, position: 3, playOrder: 1, movie);

    // Act
    var result = await Sender.Send(
      new GetPickListQuery { DraftPartId = draftPartPublicId, CallerPublicId = hostPublicId },
      TestContext.Current.CancellationToken
    );

    // Assert
    result.IsSuccess.Should().BeTrue();
    var pick = result.Value.Picks.Single();
    pick.PlayOrder.Should().Be(1);
    pick.Position.Should().Be(3);
    pick.MovieImdbId.Should().Be(movie.ImdbId);
    pick.MovieTitle.Should().Be(movie.MovieTitle);
    pick.PlayedByParticipantKindValue.Should().Be(ParticipantKind.Drafter.Value);
    pick.Veto.Should().BeNull();
    pick.HasCommissionerOverride.Should().BeFalse();
  }

  // -------------------------------------------------------------------------
  // Multiple picks — ordering
  // -------------------------------------------------------------------------

  [Fact]
  public async Task GetPickList_WithMultiplePicks_ShouldReturnAllPicksOrderedByPlayOrderAsync()
  {
    // Arrange
    var (draftPartPublicId, drafter1PublicId, drafter2PublicId, hostPublicId, _) =
      await SetupStartedDraftPartAsync();
    var movie1 = await CreateMovieAsync();
    var movie2 = await CreateMovieAsync();
    var movie3 = await CreateMovieAsync();

    await PlayPickAsync(draftPartPublicId, drafter1PublicId, position: 1, playOrder: 1, movie1);
    await PlayPickAsync(draftPartPublicId, drafter2PublicId, position: 2, playOrder: 2, movie2);
    await PlayPickAsync(draftPartPublicId, drafter1PublicId, position: 3, playOrder: 3, movie3);

    // Act
    var result = await Sender.Send(
      new GetPickListQuery { DraftPartId = draftPartPublicId, CallerPublicId = hostPublicId },
      TestContext.Current.CancellationToken
    );

    // Assert
    result.IsSuccess.Should().BeTrue();
    result.Value.Picks.Should().HaveCount(3);
    result.Value.Picks[0].PlayOrder.Should().Be(1);
    result.Value.Picks[1].PlayOrder.Should().Be(2);
    result.Value.Picks[2].PlayOrder.Should().Be(3);
  }

  // -------------------------------------------------------------------------
  // Veto — applied, not overridden
  // -------------------------------------------------------------------------

  [Fact]
  public async Task GetPickList_WhenPickIsVetoed_ShouldPopulateVetoAsync()
  {
    // Arrange
    var (draftPartPublicId, drafter1PublicId, _, hostPublicId, _) =
      await SetupStartedDraftPartAsync();
    var movie = await CreateMovieAsync();
    await PlayPickAsync(draftPartPublicId, drafter1PublicId, position: 1, playOrder: 1, movie);

    await Sender.Send(
      new ApplyVetoCommand
      {
        DraftPartId = draftPartPublicId,
        PlayOrder = 1,
        ParticipantPublicId = drafter1PublicId,
        ParticipantKind = ParticipantKind.Drafter,
        ActorPublicId = drafter1PublicId,
      },
      TestContext.Current.CancellationToken
    );

    // Act
    var result = await Sender.Send(
      new GetPickListQuery { DraftPartId = draftPartPublicId, CallerPublicId = hostPublicId },
      TestContext.Current.CancellationToken
    );

    // Assert
    result.IsSuccess.Should().BeTrue();
    var pick = result.Value.Picks.Single();
    pick.Veto.Should().NotBeNull();
    pick.Veto.IsOverridden.Should().BeFalse();
    pick.Veto.Override.Should().BeNull();
    pick.Veto.IssuedByParticipantKindValue.Should().Be(ParticipantKind.Drafter.Value);
  }

  [Fact]
  public async Task GetPickList_WhenPickIsNotVetoed_VetoShouldBeNullAsync()
  {
    // Arrange
    var (draftPartPublicId, drafter1PublicId, drafter2PublicId, hostPublicId, _) =
      await SetupStartedDraftPartAsync();
    var movie1 = await CreateMovieAsync();
    var movie2 = await CreateMovieAsync();

    // Play two picks; veto only the second
    await PlayPickAsync(draftPartPublicId, drafter1PublicId, position: 1, playOrder: 1, movie1);
    await PlayPickAsync(draftPartPublicId, drafter2PublicId, position: 2, playOrder: 2, movie2);

    await Sender.Send(
      new ApplyVetoCommand
      {
        DraftPartId = draftPartPublicId,
        PlayOrder = 2,
        ParticipantPublicId = drafter2PublicId,
        ParticipantKind = ParticipantKind.Drafter,
        ActorPublicId = drafter2PublicId,
      },
      TestContext.Current.CancellationToken
    );

    // Act
    var result = await Sender.Send(
      new GetPickListQuery { DraftPartId = draftPartPublicId, CallerPublicId = hostPublicId },
      TestContext.Current.CancellationToken
    );

    // Assert
    result.IsSuccess.Should().BeTrue();
    result.Value.Picks.Should().HaveCount(2);
    result.Value.Picks[0].Veto.Should().BeNull();
    result.Value.Picks[1].Veto.Should().NotBeNull();
  }

  // -------------------------------------------------------------------------
  // Veto override
  // -------------------------------------------------------------------------

  [Fact]
  public async Task GetPickList_WhenVetoIsOverridden_ShouldPopulateOverrideAsync()
  {
    // Arrange — veto overrides are not allowed in Standard drafts, so use MiniMega here
    var (draftPartPublicId, drafter1PublicId, drafter2PublicId, hostPublicId, _) =
      await SetupStartedDraftPartAsync(DraftType.MiniMega.Value);

    // Veto overrides are only ever usable if explicitly granted — there is no baseline
    // "starting" override the way there is for vetoes. SetupStartedDraftPartAsync only
    // sets up 2 drafters (shared by many tests in this file), so add a third here and
    // grant drafter2 a bonus override via a draft position: SeriesPolicyRules.ComputeMaxVetoOverrides
    // grants zero overrides to exactly-2-participant Mega/Super/mini-Mega drafts.
    var peopleFactory = new PeopleFactory(Sender, Faker);
    var person3Id = await peopleFactory.CreateAndSavePersonAsync();
    var drafter3PublicId = (
      await Sender.Send(new CreateDrafterCommand(person3Id), TestContext.Current.CancellationToken)
    ).Value;
    await Sender.Send(
      new AddParticipantToDraftPartCommand
      {
        DraftPartId = draftPartPublicId,
        ParticipantPublicId = drafter3PublicId,
        ParticipantKind = ParticipantKind.Drafter,
      },
      TestContext.Current.CancellationToken
    );

    await Sender.Send(
      new SetDraftPositionsCommand
      {
        DraftPartId = draftPartPublicId,
        Positions =
        [
          new DraftPositionRequest { Name = "P1", Picks = [1] },
          new DraftPositionRequest
          {
            Name = "P2",
            Picks = [2],
            HasBonusVetoOverride = true,
          },
          new DraftPositionRequest { Name = "P3", Picks = [3] },
        ],
      },
      TestContext.Current.CancellationToken
    );

    var p1PositionId = await GetPositionPublicIdByNameAsync(draftPartPublicId, "P1");
    var p2PositionId = await GetPositionPublicIdByNameAsync(draftPartPublicId, "P2");
    var p3PositionId = await GetPositionPublicIdByNameAsync(draftPartPublicId, "P3");

    await Sender.Send(
      new AssignParticipantToDraftPositionCommand
      {
        DraftPartId = draftPartPublicId,
        PositionPublicId = p1PositionId,
        ParticipantPublicId = drafter1PublicId,
        ParticipantKind = ParticipantKind.Drafter,
      },
      TestContext.Current.CancellationToken
    );
    await Sender.Send(
      new AssignParticipantToDraftPositionCommand
      {
        DraftPartId = draftPartPublicId,
        PositionPublicId = p2PositionId,
        ParticipantPublicId = drafter2PublicId,
        ParticipantKind = ParticipantKind.Drafter,
      },
      TestContext.Current.CancellationToken
    );
    await Sender.Send(
      new AssignParticipantToDraftPositionCommand
      {
        DraftPartId = draftPartPublicId,
        PositionPublicId = p3PositionId,
        ParticipantPublicId = drafter3PublicId,
        ParticipantKind = ParticipantKind.Drafter,
      },
      TestContext.Current.CancellationToken
    );

    var movie = await CreateMovieAsync();
    await PlayPickAsync(draftPartPublicId, drafter1PublicId, position: 1, playOrder: 1, movie);

    await Sender.Send(
      new ApplyVetoCommand
      {
        DraftPartId = draftPartPublicId,
        PlayOrder = 1,
        ParticipantPublicId = drafter1PublicId,
        ParticipantKind = ParticipantKind.Drafter,
        ActorPublicId = drafter1PublicId,
      },
      TestContext.Current.CancellationToken
    );

    await Sender.Send(
      new ApplyVetoOverrideCommand
      {
        DraftPartId = draftPartPublicId,
        PlayOrder = 1,
        ParticipantIdValue = drafter2PublicId,
        ParticipantKind = ParticipantKind.Drafter,
        ActorPublicId = drafter2PublicId,
      },
      TestContext.Current.CancellationToken
    );

    // Act
    var result = await Sender.Send(
      new GetPickListQuery { DraftPartId = draftPartPublicId, CallerPublicId = hostPublicId },
      TestContext.Current.CancellationToken
    );

    // Assert
    result.IsSuccess.Should().BeTrue();
    var pick = result.Value.Picks.Single();
    pick.Veto.Should().NotBeNull();
    pick.Veto.IsOverridden.Should().BeTrue();
    pick.Veto.Override.Should().NotBeNull();
    pick.Veto.Override.IssuedByParticipantKindValue.Should().Be(ParticipantKind.Drafter.Value);
  }

  // -------------------------------------------------------------------------
  // Commissioner override
  // -------------------------------------------------------------------------

  [Fact]
  public async Task GetPickList_WhenPickHasCommissionerOverride_ShouldSetFlagAsync()
  {
    // Arrange
    var (draftPartPublicId, drafter1PublicId, _, hostPublicId, _) =
      await SetupStartedDraftPartAsync();
    var movie = await CreateMovieAsync();
    await PlayPickAsync(draftPartPublicId, drafter1PublicId, position: 1, playOrder: 1, movie);

    await Sender.Send(
      new ApplyCommissionerOverrideCommand { DraftPartId = draftPartPublicId, PlayOrder = 1 },
      TestContext.Current.CancellationToken
    );

    // Act
    var result = await Sender.Send(
      new GetPickListQuery { DraftPartId = draftPartPublicId, CallerPublicId = hostPublicId },
      TestContext.Current.CancellationToken
    );

    // Assert
    result.IsSuccess.Should().BeTrue();
    var pick = result.Value.Picks.Single();
    pick.HasCommissionerOverride.Should().BeTrue();
    pick.Veto.Should().BeNull();
  }

  [Fact]
  public async Task GetPickList_WhenPickHasNoCommissionerOverride_FlagShouldBeFalseAsync()
  {
    // Arrange
    var (draftPartPublicId, drafter1PublicId, _, hostPublicId, _) =
      await SetupStartedDraftPartAsync();
    var movie = await CreateMovieAsync();
    await PlayPickAsync(draftPartPublicId, drafter1PublicId, position: 1, playOrder: 1, movie);

    // Act
    var result = await Sender.Send(
      new GetPickListQuery { DraftPartId = draftPartPublicId, CallerPublicId = hostPublicId },
      TestContext.Current.CancellationToken
    );

    // Assert
    result.IsSuccess.Should().BeTrue();
    result.Value.Picks.Single().HasCommissionerOverride.Should().BeFalse();
  }

  // -------------------------------------------------------------------------
  // Mixed: veto + commissioner override on separate picks
  // -------------------------------------------------------------------------

  [Fact]
  public async Task GetPickList_MixedOverrides_ShouldReflectEachPickCorrectlyAsync()
  {
    // Arrange — pick 1: commissioner override; pick 2: veto; pick 3: plain
    var (draftPartPublicId, drafter1PublicId, drafter2PublicId, hostPublicId, _) =
      await SetupStartedDraftPartAsync();
    var movie1 = await CreateMovieAsync();
    var movie2 = await CreateMovieAsync();
    var movie3 = await CreateMovieAsync();

    await PlayPickAsync(draftPartPublicId, drafter1PublicId, position: 1, playOrder: 1, movie1);
    await PlayPickAsync(draftPartPublicId, drafter2PublicId, position: 2, playOrder: 2, movie2);

    // Apply commissioner override to pick 1 (no veto guard on overrides)
    await Sender.Send(
      new ApplyCommissionerOverrideCommand { DraftPartId = draftPartPublicId, PlayOrder = 1 },
      TestContext.Current.CancellationToken
    );
    // Veto pick 2 while it is still the max playOrder, then play pick 3
    await Sender.Send(
      new ApplyVetoCommand
      {
        DraftPartId = draftPartPublicId,
        PlayOrder = 2,
        ParticipantPublicId = drafter2PublicId,
        ParticipantKind = ParticipantKind.Drafter,
        ActorPublicId = drafter2PublicId,
      },
      TestContext.Current.CancellationToken
    );

    await PlayPickAsync(draftPartPublicId, drafter1PublicId, position: 3, playOrder: 3, movie3);

    // Act
    var result = await Sender.Send(
      new GetPickListQuery { DraftPartId = draftPartPublicId, CallerPublicId = hostPublicId },
      TestContext.Current.CancellationToken
    );

    // Assert
    result.IsSuccess.Should().BeTrue();
    var picks = result.Value.Picks;
    picks.Should().HaveCount(3);

    picks[0].HasCommissionerOverride.Should().BeTrue();
    picks[0].Veto.Should().BeNull();

    picks[1].HasCommissionerOverride.Should().BeFalse();
    picks[1].Veto.Should().NotBeNull();
    picks[1].Veto!.IsOverridden.Should().BeFalse();

    picks[2].HasCommissionerOverride.Should().BeFalse();
    picks[2].Veto.Should().BeNull();
  }

  // -------------------------------------------------------------------------
  // IsRevealed flag
  // -------------------------------------------------------------------------

  [Fact]
  public async Task GetPickList_WhenPickIsNotRevealed_IsRevealedShouldBeFalseAsync()
  {
    // Arrange
    var (draftPartPublicId, drafter1PublicId, _, hostPublicId, _) =
      await SetupStartedDraftPartAsync();
    var movie = await CreateMovieAsync();
    await PlayPickAsync(draftPartPublicId, drafter1PublicId, position: 1, playOrder: 1, movie);

    // Act
    var result = await Sender.Send(
      new GetPickListQuery { DraftPartId = draftPartPublicId, CallerPublicId = hostPublicId },
      TestContext.Current.CancellationToken
    );

    // Assert
    result.IsSuccess.Should().BeTrue();
    result.Value.Picks.Single().IsRevealed.Should().BeFalse();
  }

  [Fact]
  public async Task GetPickList_WhenPickIsRevealed_IsRevealedShouldBeTrueAsync()
  {
    // Arrange
    var (draftPartPublicId, drafter1PublicId, _, hostPublicId, hostUserPublicId) =
      await SetupStartedDraftPartAsync();
    var movie = await CreateMovieAsync();
    await PlayPickAsync(draftPartPublicId, drafter1PublicId, position: 1, playOrder: 1, movie);

    await Sender.Send(
      new RevealPickCommand
      {
        DraftPartId = draftPartPublicId,
        PlayOrder = 1,
        UserPublicId = hostUserPublicId,
      },
      TestContext.Current.CancellationToken
    );

    // Act
    var result = await Sender.Send(
      new GetPickListQuery { DraftPartId = draftPartPublicId, CallerPublicId = hostPublicId },
      TestContext.Current.CancellationToken
    );

    // Assert
    result.IsSuccess.Should().BeTrue();
    result.Value.Picks.Single().IsRevealed.Should().BeTrue();
  }

  // -------------------------------------------------------------------------
  // Visibility — non-host caller
  // -------------------------------------------------------------------------

  [Fact]
  public async Task GetPickList_WhenCallerIsNotPrimaryHost_ShouldSeeOwnPicksAndRevealedPicksAsync()
  {
    // Arrange — pick 1 by drafter1 (not revealed), pick 2 by drafter2 (revealed)
    var (draftPartPublicId, drafter1PublicId, drafter2PublicId, _, hostUserPublicId) =
      await SetupStartedDraftPartAsync();
    var movie1 = await CreateMovieAsync();
    var movie2 = await CreateMovieAsync();

    await Sender.Send(
      new PlayPickCommand
      {
        DraftPartId = draftPartPublicId,
        Position = 1,
        PlayOrder = 1,
        ParticipantPublicId = drafter1PublicId,
        ParticipantKind = ParticipantKind.Drafter,
        MoviePublicId = movie1.PublicId,
        ActedByPublicId = drafter1PublicId,
      },
      TestContext.Current.CancellationToken
    );

    await Sender.Send(
      new PlayPickCommand
      {
        DraftPartId = draftPartPublicId,
        Position = 2,
        PlayOrder = 2,
        ParticipantPublicId = drafter2PublicId,
        ParticipantKind = ParticipantKind.Drafter,
        MoviePublicId = movie2.PublicId,
        ActedByPublicId = drafter2PublicId,
      },
      TestContext.Current.CancellationToken
    );

    await Sender.Send(
      new RevealPickCommand
      {
        DraftPartId = draftPartPublicId,
        PlayOrder = 2,
        UserPublicId = hostUserPublicId,
      },
      TestContext.Current.CancellationToken
    );

    // Act — drafter1 (non-host): sees own pick 1 + revealed pick 2
    var result = await Sender.Send(
      new GetPickListQuery { DraftPartId = draftPartPublicId, CallerPublicId = drafter1PublicId },
      TestContext.Current.CancellationToken
    );

    // Assert
    result.IsSuccess.Should().BeTrue();
    result.Value.Picks.Should().HaveCount(2);
    result.Value.Picks[0].PlayOrder.Should().Be(1);
    result.Value.Picks[1].PlayOrder.Should().Be(2);
    result.Value.Picks[1].IsRevealed.Should().BeTrue();
  }

  // -------------------------------------------------------------------------
  // Helpers
  // -------------------------------------------------------------------------

  /// <summary>
  /// Sets up a draft part with two drafters and a primary host. Returns the
  /// host's own domain public id (for GetPickListQuery.CallerPublicId, which
  /// expects a domain actor id) AND the host's linked UserPublicId (for
  /// RevealPickCommand.UserPublicId, which is resolved through
  /// User -> Person -> Host and must NOT be the host's own public id).
  /// </summary>
  private async Task<(
    string DraftPartPublicId,
    string Drafter1PublicId,
    string Drafter2PublicId,
    string HostPublicId,
    string HostUserPublicId
  )> SetupStartedDraftPartAsync(int? draftTypeValue = null)
  {
    var seriesId = await CreateSeriesAsync();
    var draftPublicId = await CreateDraftAsync(seriesId, draftTypeValue);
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

    // Link the host's Person to a fake User so RevealPickCommand (which
    // resolves UserPublicId -> Person -> Host) has something real to chase.
    var hostUserPublicId = await LinkPersonToNewUserAsync(hostPersonId);

    await Sender.Send(
      new SetDraftPartStatusCommand
      {
        DraftPublicId = draftPublicId,
        PartIndex = 1,
        Action = DraftPartStatusAction.Start,
      },
      TestContext.Current.CancellationToken
    );

    return (draftPartPublicId, drafter1PublicId, drafter2PublicId, hostPublicId, hostUserPublicId);
  }

  /// <summary>
  /// Registers a fake User and links it to the given Person via
  /// LinkUserPersonCommand. Returns the new User's public id.
  /// </summary>
  private async Task<string> LinkPersonToNewUserAsync(string personPublicId)
  {
    var userId = Guid.NewGuid();
    var userPublicId = FakeUsersApi.RegisterUser(userId, $"u_{Faker.Random.AlphaNumeric(16)}");

    var linkResult = await Sender.Send(
      new LinkUserPersonCommand { PublicId = personPublicId, UserId = userId },
      TestContext.Current.CancellationToken
    );

    linkResult
      .IsSuccess.Should()
      .BeTrue("test setup must be able to link a fresh Person to a fresh User");

    return userPublicId;
  }

  private async Task PlayPickAsync(
    string draftPartPublicId,
    string drafterPublicId,
    int position,
    int playOrder,
    Movie movie
  )
  {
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

  private async Task<Movie> CreateMovieAsync()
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
    return movie;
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

  private async Task<string> CreateDraftAsync(string seriesId, int? draftTypeValue = null)
  {
    var draftResult = await Sender.Send(
      new CreateDraftCommand
      {
        Title = Faker.Company.CompanyName(),
        DraftType = draftTypeValue ?? DraftType.Standard.Value,
        SeriesId = seriesId,
      },
      TestContext.Current.CancellationToken
    );

    // CreateDraft auto-creates part index 1 (min=1, max=7) when no Parts are supplied.
    return draftResult.Value;
  }

  private async Task<string> GetPositionPublicIdByNameAsync(
    string draftPartPublicId,
    string positionName
  )
  {
    var partId = await DbContext
      .DraftParts.Where(dp => dp.PublicId == draftPartPublicId)
      .Select(dp => dp.Id)
      .FirstAsync(TestContext.Current.CancellationToken);

    return await DbContext
      .DraftPositions.Where(pos => pos.GameBoard.DraftPartId == partId && pos.Name == positionName)
      .Select(pos => pos.PublicId)
      .FirstAsync(TestContext.Current.CancellationToken);
  }
}
