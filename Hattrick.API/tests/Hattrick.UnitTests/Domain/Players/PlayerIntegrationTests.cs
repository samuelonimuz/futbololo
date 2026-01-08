using Hattrick.Domain.Clubs;
using Hattrick.Domain.Finances;
using Hattrick.Domain.Players;
using Hattrick.Domain.World;

namespace Hattrick.UnitTests.Domain.Players;

public class PlayerIntegrationTests
{
    [Fact]
    public void Player_CreateWithValuationPolicy_CalculatesMarketValueCorrectly()
    {
        var clubId = ClubId.Create(Guid.NewGuid().ToString());
        var information = PlayerTestHelpers.CreateValidPlayerInformation(
            naturalPosition: PlayerPosition.ST,
            dateOfBirth: new DateOnly(2000, 1, 1) // 25 years old
        );
        var valuationPolicy = new DefaultPlayerValuationPolicy();

        var player = Player.Create(
            information: information,
            currentClubId: clubId,
            clubTier: Tier.A,
            contractDurationSeasons: 3,
            contractStart: new DateOnly(2024, 1, 1),
            contractEnd: new DateOnly(2027, 1, 1),
            shirtNumber: 9,
            valuationPolicy: valuationPolicy,
            trainingLevel: 5,
            isOnTransferList: false
        );

        Assert.NotNull(player.MarketValue);
        Assert.True(player.MarketValue.Amount > 0);
        Assert.Equal("EUR", player.MarketValue.Currency);
    }

    [Fact]
    public void Player_TransferTo_UpdatesOnlyCareerProperties()
    {
        var player = PlayerTestHelpers.CreateValidPlayerWithInformation();
        var originalInformation = player.Information;
        var newClubId = ClubId.Create(Guid.NewGuid().ToString());
        var newContractStart = new DateOnly(2026, 1, 1);
        var newContractEnd = new DateOnly(2029, 1, 1);
        var newShirtNumber = 7;

        player.TransferTo(newClubId, newContractStart, newContractEnd, newShirtNumber);

        // Information should remain unchanged
        Assert.Equal(originalInformation, player.Information);
        Assert.Equal(originalInformation.FullName, player.Information.FullName);
        Assert.Equal(originalInformation.NaturalPosition, player.Information.NaturalPosition);

        // Career properties should be updated
        Assert.Equal(newClubId, player.CurrentClubId);
        Assert.Equal(newContractStart, player.ContractStart);
        Assert.Equal(newContractEnd, player.ContractEnd);
        Assert.Equal(newShirtNumber, player.ShirtNumber);
        Assert.False(player.IsOnTransferList);
    }

    [Fact]
    public void Player_DifferentPositions_AllWorkCorrectly()
    {
        var positions = new[]
        {
            PlayerPosition.GK, PlayerPosition.CB, PlayerPosition.LB, PlayerPosition.RB,
            PlayerPosition.CDM, PlayerPosition.CM, PlayerPosition.CAM,
            PlayerPosition.LM, PlayerPosition.RM, PlayerPosition.LW,
            PlayerPosition.RW, PlayerPosition.ST, PlayerPosition.CF
        };

        foreach (var position in positions)
        {
            var information = PlayerTestHelpers.CreateValidPlayerInformation(naturalPosition: position);
            var player = PlayerTestHelpers.CreateValidPlayerWithInformation(information: information);

            Assert.Equal(position, player.Information.NaturalPosition);
            Assert.NotNull(player.Information);
            Assert.NotNull(player.Stats);
            Assert.NotNull(player.Status);
        }
    }

    [Fact]
    public void Player_AllPreferredFoots_WorkCorrectly()
    {
        var preferredFeet = new[] { PreferredFoot.Right, PreferredFoot.Left, PreferredFoot.Both };

        foreach (var foot in preferredFeet)
        {
            var information = PlayerTestHelpers.CreateValidPlayerInformation(preferredFoot: foot);
            var player = PlayerTestHelpers.CreateValidPlayerWithInformation(information: information);

            Assert.Equal(foot, player.Information.PreferredFoot);
        }
    }

    [Fact]
    public void Player_NullSecondaryPosition_WorksCorrectly()
    {
        var information = PlayerTestHelpers.CreateValidPlayerInformation(secondaryPosition: null);
        var player = PlayerTestHelpers.CreateValidPlayerWithInformation(information: information);

        Assert.Null(player.Information.SecondaryPosition);
    }

    [Fact]
    public void Player_WithAndWithoutPhysicalAttributes_WorksCorrectly()
    {
        // Player with physical attributes
        var infoWithPhysical = PlayerTestHelpers.CreateValidPlayerInformation(
            heightCm: 185,
            weightKg: 80
        );
        var playerWithPhysical = PlayerTestHelpers.CreateValidPlayerWithInformation(
            information: infoWithPhysical
        );

        Assert.Equal(185, playerWithPhysical.Information.HeightCm);
        Assert.Equal(80, playerWithPhysical.Information.WeightKg);

        // Player without physical attributes
        var infoWithoutPhysical = PlayerTestHelpers.CreateValidPlayerInformation(
            heightCm: null,
            weightKg: null
        );
        var playerWithoutPhysical = PlayerTestHelpers.CreateValidPlayerWithInformation(
            information: infoWithoutPhysical
        );

        Assert.Null(playerWithoutPhysical.Information.HeightCm);
        Assert.Null(playerWithoutPhysical.Information.WeightKg);
    }

    [Fact]
    public void Player_ContractOperations_WorkCorrectly()
    {
        var player = PlayerTestHelpers.CreateValidPlayerWithInformation(
            contractStart: new DateOnly(2024, 1, 1),
            contractEnd: new DateOnly(2026, 1, 1)
        );

        // Test contract renewal
        var originalContractEnd = player.ContractEnd;
        player.RenewContract(12); // Add 12 months

        Assert.Equal(originalContractEnd?.AddMonths(12), player.ContractEnd);
        Assert.Equal(3, player.ContractDurationSeasons); // Should be updated
    }

    [Fact]
    public void Player_MarketValueOperations_WorkCorrectly()
    {
        var player = PlayerTestHelpers.CreateValidPlayerWithInformation();
        var newMarketValue = new Money(2_500_000m, "EUR");

        player.UpdateMarketValue(newMarketValue);

        Assert.Equal(2_500_000m, player.MarketValue.Amount);
        Assert.Equal("EUR", player.MarketValue.Currency);
    }

    [Fact]
    public void Player_TrainingOperations_WorkCorrectly()
    {
        var player = PlayerTestHelpers.CreateValidPlayerWithInformation(trainingLevel: 1);

        Assert.True(player.CanIncreaseTrainingLevel());

        player.IncreaseTrainingLevel();
        Assert.Equal(2, player.TrainingLevel);

        // Test max level
        for (int i = 2; i < Player.MaxTrainingLevel; i++)
        {
            player.IncreaseTrainingLevel();
        }

        Assert.Equal(Player.MaxTrainingLevel, player.TrainingLevel);
        Assert.False(player.CanIncreaseTrainingLevel());

        Assert.Throws<InvalidOperationException>(() => player.IncreaseTrainingLevel());
    }

    [Fact]
    public void Player_TransferListOperations_WorkCorrectly()
    {
        var player = PlayerTestHelpers.CreateValidPlayerWithInformation(isOnTransferList: false);

        Assert.False(player.IsOnTransferList);

        player.PutOnTransferList();
        Assert.True(player.IsOnTransferList);

        player.RemoveFromTransferList();
        Assert.False(player.IsOnTransferList);
    }

    [Fact]
    public void Player_HasActiveContract_WorksCorrectly()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var player = PlayerTestHelpers.CreateValidPlayerWithInformation(
            contractStart: today.AddDays(-30),
            contractEnd: today.AddDays(30)
        );

        Assert.True(player.HasActiveContract(today));

        // Test expired contract
        var expiredPlayer = PlayerTestHelpers.CreateValidPlayerWithInformation(
            contractStart: today.AddDays(-60),
            contractEnd: today.AddDays(-1)
        );

        Assert.False(expiredPlayer.HasActiveContract(today));

        // Test future contract
        var futurePlayer = PlayerTestHelpers.CreateValidPlayerWithInformation(
            contractStart: today.AddDays(1),
            contractEnd: today.AddDays(30)
        );

        Assert.False(futurePlayer.HasActiveContract(today));
    }
}
