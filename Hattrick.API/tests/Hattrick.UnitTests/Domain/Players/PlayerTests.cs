using Hattrick.Domain.Clubs;
using Hattrick.Domain.Finances;
using Hattrick.Domain.Players;
using Hattrick.Domain.World;

namespace Hattrick.UnitTests.Domain.Players;

public class PlayerTests
{
    private static Player CreateValidPlayer(
        int trainingLevel = 1,
        int overallRating = 75,
        int shirtNumber = 10,
        DateOnly? contractStart = null,
        DateOnly? contractEnd = null,
        bool isOnTransferList = false,
        Money? marketValue = null)
    {
        var id = PlayerId.Create(Guid.NewGuid().ToString());
        var clubId = ClubId.Create(Guid.NewGuid().ToString());

        var start = contractStart ?? new DateOnly(2025, 7, 1);
        var end = contractEnd ?? new DateOnly(2027, 6, 30);

        var stats = PlayerStats.Create(
            attacking: 60,
            defending: 55,
            passing: 70,
            dribbling: 65,
            pace: 72,
            stamina: 68,
            goalkeeping: 10,
            mental: 60
        );

        var nationality = Country.Create("Belgium", "BE");

        var playerInformation = PlayerInformation.Create(
            fullName: "John Doe",
            faceUrl: "https://example.com/face.png",
            dateOfBirth: new DateOnly(2002, 3, 10),
            nationality: nationality,
            heightCm: 180,
            weightKg: 75,
            preferredFoot: PreferredFoot.Right,
            naturalPosition: PlayerPosition.CM,
            secondaryPosition: PlayerPosition.CAM
        );

        return Player.CreateWithStats(
            playerId: id,
            information: playerInformation,
            currentClubId: clubId,
            overallRating: overallRating,
            contractDurationSeasons: 2,
            contractStart: start,
            contractEnd: end,
            marketValue: marketValue ?? new Money(1_000_000m, "EUR"),
            shirtNumber: shirtNumber,
            stats: stats,
            trainingLevel: trainingLevel,
            isOnTransferList: isOnTransferList
        );
    }

    [Fact]
    public void CreateWithStats_ValidPlayer_SetsProperties()
    {
        var player = CreateValidPlayer();

        Assert.NotNull(player.Id);
        Assert.Equal("John Doe", player.Information.FullName);
        Assert.Equal(PlayerPosition.CM, player.Information.NaturalPosition);
        Assert.Equal(1, player.TrainingLevel);
        Assert.False(player.IsOnTransferList);
        Assert.NotNull(player.Stats);
        Assert.NotNull(player.Status);
        Assert.True(player.Status.IsAvailable);
        Assert.False(player.Status.IsInjured);

        Assert.NotNull(player.Information.Nationality);
        Assert.Equal("BE", player.Information.Nationality.IsoCode);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void CreateWithStats_EmptyFullName_Throws(string name)
    {
        var id = PlayerId.Create(Guid.NewGuid().ToString());
        var clubId = ClubId.Create(Guid.NewGuid().ToString());

        var stats = PlayerStats.Create(50, 50, 50, 50, 50, 50, 50, 50);
        var nationality = Country.Create("Belgium", "BE");

        var playerInformation = PlayerInformation.Create(
            fullName: name,
            faceUrl: "x",
            dateOfBirth: new DateOnly(2000, 1, 1),
            nationality: nationality,
            heightCm: null,
            weightKg: null,
            preferredFoot: PreferredFoot.Right,
            naturalPosition: PlayerPosition.CM,
            secondaryPosition: null
        );

        Assert.Throws<ArgumentException>(() =>
            Player.CreateWithStats(
                playerId: id,
                information: playerInformation,
                currentClubId: clubId,
                overallRating: 50,
                contractDurationSeasons: 1,
                contractStart: new DateOnly(2025, 1, 1),
                contractEnd: new DateOnly(2026, 1, 1),
                marketValue: new Money(1000m, "EUR"),
                shirtNumber: 10,
                stats: stats
            )
        );
    }

    [Theory]
    [InlineData(0)]
    [InlineData(11)]
    public void CreateWithStats_InvalidTrainingLevel_Throws(int trainingLevel)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            CreateValidPlayer(trainingLevel: trainingLevel)
        );
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(100)]
    public void CreateWithStats_InvalidOverallRating_Throws(int overall)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            CreateValidPlayer(overallRating: overall)
        );
    }

    [Fact]
    public void CreateWithStats_ContractEndBeforeStart_Throws()
    {
        var start = new DateOnly(2026, 1, 1);
        var end = new DateOnly(2025, 12, 31);

        Assert.Throws<ArgumentException>(() =>
            CreateValidPlayer(contractStart: start, contractEnd: end)
        );
    }

    [Theory]
    [InlineData(0)]
    [InlineData(100)]
    public void CreateWithStats_InvalidShirtNumber_Throws(int shirtNumber)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            CreateValidPlayer(shirtNumber: shirtNumber)
        );
    }

    [Fact]
    public void IncreaseTrainingLevel_WhenBelowMax_Increments()
    {
        var player = CreateValidPlayer(trainingLevel: 1);

        player.IncreaseTrainingLevel();

        Assert.Equal(2, player.TrainingLevel);
    }

    [Fact]
    public void IncreaseTrainingLevel_WhenAtMax_Throws()
    {
        var player = CreateValidPlayer(trainingLevel: Player.MaxTrainingLevel);

        Assert.Throws<InvalidOperationException>(() => player.IncreaseTrainingLevel());
    }

    [Fact]
    public void UpdateMarketValue_Negative_Throws()
    {
        var player = CreateValidPlayer();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            player.UpdateMarketValue(new Money(-1m, "EUR"))
        );
    }

    [Fact]
    public void UpdateMarketValue_Valid_Updates()
    {
        var player = CreateValidPlayer();

        player.UpdateMarketValue(new Money(2_500_000m, "EUR"));

        Assert.Equal(2_500_000m, player.MarketValue.Amount);
        Assert.Equal("EUR", player.MarketValue.Currency);
    }

    [Fact]
    public void TransferList_TogglesCorrectly()
    {
        var player = CreateValidPlayer(isOnTransferList: false);

        player.PutOnTransferList();
        Assert.True(player.IsOnTransferList);

        player.RemoveFromTransferList();
        Assert.False(player.IsOnTransferList);
    }

    [Fact]
    public void ChangeClub_UpdatesClubContractAndShirtNumber()
    {
        var player = CreateValidPlayer();
        var newClub = ClubId.Create(Guid.NewGuid().ToString());

        var newStart = new DateOnly(2026, 7, 1);
        var newEnd = new DateOnly(2029, 6, 30);

        player.TransferTo(newClub, newStart, newEnd, newShirtNumber: 7);

        Assert.Equal(newClub, player.CurrentClubId);
        Assert.Equal(newStart, player.ContractStart);
        Assert.Equal(newEnd, player.ContractEnd);
        Assert.Equal(7, player.ShirtNumber);
    }

    [Fact]
    public void AssignStats_OverridesStats()
    {
        var player = CreateValidPlayer();
        var newStats = PlayerStats.Create(80, 80, 80, 80, 80, 80, 20, 80);

        player.AssignStats(newStats);

        Assert.Equal(80, player.Stats.Attacking);
        Assert.Equal(20, player.Stats.Goalkeeping);
    }

    [Fact]
    public void Player_InformationComposition_WorksCorrectly()
    {
        var player = CreateValidPlayer();

        // Test that Information is properly composed
        Assert.NotNull(player.Information);
        Assert.Equal("John Doe", player.Information.FullName);
        Assert.Equal("https://example.com/face.png", player.Information.FaceUrl);
        Assert.Equal(new DateOnly(2002, 3, 10), player.Information.DateOfBirth);
        Assert.Equal(PlayerPosition.CM, player.Information.NaturalPosition);
        Assert.Equal(PlayerPosition.CAM, player.Information.SecondaryPosition);
        Assert.Equal(180, player.Information.HeightCm);
        Assert.Equal(75, player.Information.WeightKg);
        Assert.Equal(PreferredFoot.Right, player.Information.PreferredFoot);
        Assert.NotNull(player.Information.Nationality);
        Assert.Equal("BE", player.Information.Nationality.IsoCode);
    }

    [Fact]
    public void Create_WithPlayerInformation_SetsAllProperties()
    {
        var id = PlayerId.Create(Guid.NewGuid().ToString());
        var clubId = ClubId.Create(Guid.NewGuid().ToString());
        var nationality = Country.Create("Belgium", "BE");
        var valuationPolicy = new DefaultPlayerValuationPolicy();

        var playerInformation = PlayerInformation.Create(
            fullName: "Test Player",
            faceUrl: "https://test.com/face.png",
            dateOfBirth: new DateOnly(1995, 5, 15),
            nationality: nationality,
            heightCm: 185,
            weightKg: 80,
            preferredFoot: PreferredFoot.Left,
            naturalPosition: PlayerPosition.ST,
            secondaryPosition: PlayerPosition.CF
        );

        var player = Player.Create(
            information: playerInformation,
            currentClubId: clubId,
            clubTier: Tier.SS,

            contractDurationSeasons: 3,
            contractStart: new DateOnly(2024, 1, 1),
            contractEnd: new DateOnly(2027, 1, 1),
            shirtNumber: 9,
            valuationPolicy: valuationPolicy,
            trainingLevel: 5,
            isOnTransferList: false
        );

        Assert.Equal(id, player.Id);
        Assert.Equal(playerInformation, player.Information);
        Assert.Equal(clubId, player.CurrentClubId);
        Assert.Equal(5, player.TrainingLevel);
        Assert.Equal(9, player.ShirtNumber);
        Assert.False(player.IsOnTransferList);
        Assert.NotNull(player.Stats);
        Assert.NotNull(player.Status);
    }

    [Fact]
    public void ValidateState_CallsInformationValidation()
    {
        var nationality = Country.Create("Belgium", "BE");
        var invalidPlayerInformation = PlayerInformation.Create(
            fullName: "Valid Name",
            faceUrl: "https://example.com/face.png",
            dateOfBirth: new DateOnly(2002, 3, 10),
            nationality: nationality,
            heightCm: 180,
            weightKg: 75,
            preferredFoot: PreferredFoot.Right,
            naturalPosition: PlayerPosition.CM,
            secondaryPosition: null
        );

        // Create a player with invalid training level to trigger validation
        var id = PlayerId.Create(Guid.NewGuid().ToString());
        var clubId = ClubId.Create(Guid.NewGuid().ToString());
        var stats = PlayerStats.Create(50, 50, 50, 50, 50, 50, 50, 50);

        var player = new Player(
            id: id,
            information: invalidPlayerInformation,
            trainingLevel: 0, // Invalid - should be 1-10
            currentClubId: clubId,
            overallRating: 50,
            contractDurationSeasons: 1,
            contractStart: new DateOnly(2025, 1, 1),
            contractEnd: new DateOnly(2026, 1, 1),
            isOnTransferList: false,
            marketValue: new Money(1000m, "EUR"),
            shirtNumber: 10,
            titles: new List<string>(),
            stats: stats,
            status: PlayerStatus.CreateFresh(id)
        );

        // Should throw due to invalid training level
        Assert.Throws<ArgumentOutOfRangeException>(() => player.ValidateState());
    }
}