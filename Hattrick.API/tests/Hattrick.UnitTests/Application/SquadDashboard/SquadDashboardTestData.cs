using Hattrick.Application.Contracts.Data;
using Hattrick.Domain.Players;
using Hattrick.Domain.World;
using Hattrick.UnitTests.Application.TransferTests;

namespace Hattrick.UnitTests.Application.SquadDashboard;

public class SquadDashboardTestData : TransferTestData
{
    public ClubData CreateClubData(
        string clubId,
        string name = "Test Club",
        string leagueId = "league-1",
        decimal balance = 1_000_000m,
        decimal transferBudget = 500_000m,
        decimal wageBudget = 200_000m,
        string currency = "EUR",
        List<PlayerData>? players = null
    )
    {
        return new ClubData
        {
            Id = clubId,
            Name = name,
            ShieldUrl = "https://example.com/shield.png",
            LeagueId = leagueId,
            Tier = Hattrick.Domain.Clubs.Tier.B,
            tShirtColor = "Red",
            StadiumName = "Test Stadium",
            PlayerCount = players?.Count ?? 0,
            IsBackgroundClub = false,
            Players = players,
            Balance = balance,
            TransferBudget = transferBudget,
            WageBudget = wageBudget,
            Currency = currency,
            SeasonGoal = "Win Championship"
        };
    }

    public PlayerInformationData CreatePlayerInformationData(string fullName = "John Doe")
    {
        return new PlayerInformationData
        {
            FullName = fullName,
            FaceUrl = "https://example.com/face.png",
            DateOfBirth = new DateOnly(2000, 1, 1),
            Nationality = new CountryData { Name = "Belgium", IsoCode = "BE" },
            PreferredFoot = PreferredFoot.Right,
            NaturalPosition = PlayerPosition.ST,
            SecondaryPosition = null,
            HeightCm = 180,
            WeightKg = 75
        };
    }

    public PlayerData CreatePlayerData(
        string playerId,
        string fullName = "John Doe",
        string currentClubId = "club-1",
        int trainingLevel = 1,
        int overallRating = 75,
        int shirtNumber = 10,
        bool isOnTransferList = false,
        decimal marketValueAmount = 1_000_000m,
        string marketValueCurrency = "EUR",
        ClubData? currentClub = null
    )
    {
        var start = DateOnly.FromDateTime(DateTime.UtcNow);
        var end = start.AddMonths(12);

        return new PlayerData
        {
            Id = playerId,
            Information = CreatePlayerInformationData(fullName),
            TrainingLevel = trainingLevel,
            CurrentClubId = currentClubId,
            OverallRating = overallRating,
            ContractDurationSeasons = 12,
            ContractStart = start,
            ContractEnd = end,
            IsOnTransferList = isOnTransferList,
            MarketValueAmount = marketValueAmount,
            MarketValueCurrency = marketValueCurrency,
            ShirtNumber = shirtNumber,
            Titles = new List<string>(),
            Stats = null,
            CurrentClub = currentClub
        };
    }

    public TransferListPlayerData CreateTransferListPlayerData(
        string playerId,
        string fullName = "John Doe",
        string currentClubId = "club-1",
        string currentClubName = "Test Club",
        PlayerPosition position = PlayerPosition.ST,
        int overallRating = 75,
        decimal marketValueAmount = 1_000_000m,
        string marketValueCurrency = "EUR"
    )
    {
        return new TransferListPlayerData(
            Id: playerId,
            FullName: fullName,
            FaceUrl: "https://example.com/face.png",
            Nationality: new CountryData { Name = "Belgium", IsoCode = "BE" },
            NaturalPosition: position,
            DateOfBirth: new DateOnly(2000, 1, 1),
            OverallRating: overallRating,
            CurrentClubId: currentClubId,
            CurrentClubName: currentClubName,
            MarketValueAmount: marketValueAmount,
            MarketValueCurrency: marketValueCurrency
        );
    }
}
