namespace ScreenDrafts.Modules.Drafts.UnitTests.DraftParts;

public sealed class DraftPartSubDraftPairTests : DraftsBaseTest
{
  [Fact]
  public void AddSubDraft_WithMoreThanTwoParticipantsAndNoPair_ShouldFail()
  {
    var (draftPart, _) = CreateSixDrafterPart();

    var result = draftPart.AddSubDraft(1, "sd_one");

    result.Errors[0].Should().Be(SubDraftErrors.SpeedDraftRequiresExactlyTwoParticipants);
  }

  [Fact]
  public void AddSubDraft_WithSameDrafterTwice_ShouldFail()
  {
    var (draftPart, d) = CreateSixDrafterPart();

    var result = draftPart.AddSubDraft(1, "sd_one", [d[0], d[0]]);

    result.Errors[0].Should().Be(SubDraftErrors.InvalidDrafterPair);
  }

  [Fact]
  public void AddSubDraft_WithOneDrafter_ShouldFail()
  {
    var (draftPart, d) = CreateSixDrafterPart();

    var result = draftPart.AddSubDraft(1, "sd_one", [d[0]]);

    result.Errors[0].Should().Be(SubDraftErrors.InvalidDrafterPair);
  }

  [Fact]
  public void AddSubDraft_WithDrafterOutsideThePart_ShouldFail()
  {
    var (draftPart, d) = CreateSixDrafterPart();
    var outsider = new Participant(Guid.NewGuid(), ParticipantKind.Drafter);

    var result = draftPart.AddSubDraft(1, "sd_one", [d[0], outsider]);

    result.Errors[0].Should().Be(SubDraftErrors.InvalidDrafterPair);
  }

  [Fact]
  public void AdvanceSubDraft_ShouldReturnRemaindersForTheNextPairOnly()
  {
    var (draftPart, d) = CreateSixDrafterPart();
    draftPart.AddSubDraft(1, "sd_one", [d[0], d[1]]);
    draftPart.AddSubDraft(2, "sd_two", [d[2], d[3]]);
    var first = draftPart.SubDrafts.First(s => s.Index == 1);
    first.Activate();

    var result = draftPart.AdvanceSubDraft(first.Id, []);

    result.Value.Keys.Should().BeEquivalentTo([d[2], d[3]]);
    result.Value.Values.Should().AllSatisfy(remainder => remainder.Should().Be(0));
  }

  [Fact]
  public void StartingVetoes_ShouldRollOverOnlyFromSubDraftsTheDrafterPlayed()
  {
    var (draftPart, d) = CreateSixDrafterPart();
    draftPart.AddSubDraft(1, "sd_one", [d[0], d[1]]);
    draftPart.AddSubDraft(2, "sd_two", [d[2], d[3]]);
    draftPart.AddSubDraft(3, "sd_three", [d[0], d[4]]);

    draftPart.StartingVetoesForSubDraft(d[4], 3, []).Should().Be(1);
    draftPart.StartingVetoesForSubDraft(d[0], 3, []).Should().Be(2);
  }

  private static (DraftPart DraftPart, List<Participant> Drafters) CreateSixDrafterPart()
  {
    var series = CreateSeries();
    var gameplay = DraftPartGamePlaySnapshot
      .Create(minPosition: 1, maxPosition: 7, draftType: DraftType.SpeedDraft, seriesId: series.Id)
      .Value;

    var draftPart = DraftPart
      .Create(
        draftId: DraftId.CreateUnique(),
        draftPublicId: Faker.Random.AlphaNumeric(10),
        partIndex: 1,
        gameplay: gameplay,
        publicId: Faker.Random.AlphaNumeric(10)
      )
      .Value;

    var drafters = Enumerable
      .Range(0, 6)
      .Select(_ => CreateParticipantId(CreateDrafter()))
      .ToList();

    foreach (var drafter in drafters)
    {
      draftPart.AddParticipant(drafter);
    }

    return (draftPart, drafters);
  }
}
