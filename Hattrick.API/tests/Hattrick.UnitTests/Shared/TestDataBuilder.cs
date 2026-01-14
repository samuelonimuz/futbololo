using System;
using System.Collections.Generic;
using Hattrick.Application.Contracts.Data;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.Players;
using Hattrick.Domain.World;
using Hattrick.Domain.Finances;

namespace Hattrick.UnitTests.Shared;

public static class TestDataBuilder
{
    public static ClubData CreateClub(
        string? id = null,
        string name = "Club 1",
        string? leagueId = null,
        int playerCount = 11,
        string? shieldUrl = null,
        Tier tier = Tier.SS,
        string tShirtColor = "",
        string stadiumName = "",
        decimal balance = 0m,
        decimal transferBudget = 0m,
        decimal wageBudget = 0m,
        string currency = "EUR",
        string seasonGoal = "",
        List<PlayerData>? players = null
    )
    {
        var clubId = id ?? Guid.NewGuid().ToString();
        var leagueIdValue = leagueId ?? Guid.NewGuid().ToString();

        return new ClubData
        {
            Id = clubId,
            Name = name,
            ShieldUrl = shieldUrl ?? string.Empty,
            LeagueId = leagueIdValue,
            Tier = tier,
            tShirtColor = tShirtColor,
            StadiumName = stadiumName,
            PlayerCount = playerCount,
            IsBackgroundClub = false,
            Players = players ?? CreatePlayers(clubId, playerCount),
            Balance = balance,
            TransferBudget = transferBudget,
            WageBudget = wageBudget,
            Currency = currency,
            SeasonGoal = seasonGoal
        };
    }

    public static List<PlayerData> CreatePlayers(string clubId, int count = 11)
    {
        var list = new List<PlayerData>(count);
        for (var i = 0; i < count; i++)
        {
            list.Add(CreatePlayer(null, clubId, i + 1));
        }
        return list;
    }

    public static PlayerData CreatePlayer(string? id, string clubId, int shirtNumber = 1)
    {
        var playerId = id ?? Guid.NewGuid().ToString();

        return new PlayerData
        {
            Id = playerId,
            Information = new PlayerInformationData
            {
                FullName = "John Doe",
                FaceUrl = string.Empty,
                DateOfBirth = DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-20),
                Nationality = new CountryData { Name = "Country", IsoCode = "CC", FlagUrl = string.Empty },
                HeightCm = 180,
                WeightKg = 75,
                PreferredFoot = PreferredFoot.Right,
                NaturalPosition = PlayerPosition.CM,
                SecondaryPosition = null
            },
            TrainingLevel = 1,
            CurrentClubId = clubId,
            OverallRating = 50,
            ContractDurationSeasons = 1,
            ContractStart = DateOnly.FromDateTime(DateTime.UtcNow),
            ContractEnd = DateOnly.FromDateTime(DateTime.UtcNow).AddYears(1),
            IsOnTransferList = false,
            MarketValueAmount = 100000m,
            MarketValueCurrency = "EUR",
            ShirtNumber = shirtNumber,
            Titles = new List<string>(),
            Stats = new PlayerStatsData
            {
                Attacking = 50,
                Defending = 50,
                Passing = 50,
                Dribbling = 50,
                Pace = 50,
                Stamina = 50,
                Goalkeeping = 10,
                Mental = 50
            }
        };
    }
}
