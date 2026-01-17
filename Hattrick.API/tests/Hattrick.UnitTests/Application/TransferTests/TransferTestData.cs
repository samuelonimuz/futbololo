using Hattrick.Domain.Authentication;
using Hattrick.Domain.Authentication.Managers;
using Hattrick.Domain.Authentication.Users;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.Finances;
using Hattrick.Domain.Leagues;
using Hattrick.Domain.Players;
using Hattrick.Domain.Shared;
using Hattrick.UnitTests.Application.TransferTests.SetUp;

namespace Hattrick.UnitTests.Application.TransferTests;

public class TransferTestData
{
    public string NewGuid() => Guid.NewGuid().ToString();

    public LeagueId CreateLeagueId() => LeagueId.Create();

    public Country CreateCountry() => Country.Create("Belgium", "BE");

    private UserId CreateUserId(string? guid = null)
        => UserId.Create(guid ?? NewGuid()); // ✅ DO NOT use "user-1"

    public PlayerInformation CreatePlayerInfo(string fullName = "John Doe")
        => PlayerInformation.Create(
            fullName: fullName,
            faceUrl: "https://example.com/face.png",
            dateOfBirth: new DateOnly(2000, 1, 1),
            nationality: CreateCountry(),
            preferredFoot: PreferredFoot.Right,
            naturalPosition: PlayerPosition.ST,
            secondaryPosition: null,
            heightCm: 180,
            weightKg: 75
        );

    public Club CreateClub(
        string name,
        decimal transferBudget,
        string currency = "EUR",
        Tier tier = Tier.B,
        ClubId? forcedId = null
    )
    {
        var setupPolicy = new TestClubSetupPolicy(
            balance: 1_000_000m,
            transfer: transferBudget,
            wage: 500_000m,
            currency: currency
        );

        return Club.Create(
            name: name,
            shieldUrl: "https://shield",
            leagueId: CreateLeagueId(),
            tier: tier,
            tShirtColor: "Red",
            stadiumName: "Stadium",
            isBackgroundClub: false,
            setupPolicy: setupPolicy,
            currentLineup: null,
            clubId: forcedId
        );
    }

    public Manager CreateManager()
    {
        return Manager.Create(
            userId: CreateUserId(),
            displayName: "Coach",
            nationality: CreateCountry(),
            profilePictureUrl: null
        );
    }

    public Manager CreateHiredManager(Club club)
    {
        var manager = CreateManager();
        manager.SignContract(club.LeagueId, club.Id);
        return manager;
    }

    public Player CreatePlayer(
        Club club,
        int shirtNumber,
        bool onTransferList,
        Money marketValue,
        PlayerId? forcedId = null,
        string fullName = "John Doe"
    )
    {
        var start = DateOnly.FromDateTime(DateTime.UtcNow);
        var end = start.AddMonths(12);

        var valuationPolicy = new TestPlayerValuationPolicy(marketValue);

        var p = Player.Create(
            information: CreatePlayerInfo(fullName),
            currentClubId: club.Id,
            clubTier: club.Tier,
            contractDurationSeasons: 12,
            contractStart: start,
            contractEnd: end,
            shirtNumber: shirtNumber,
            valuationPolicy: valuationPolicy,
            trainingLevel: 1,
            isOnTransferList: onTransferList,
            forcedId: forcedId,
            forcedStats: null
        );
        
        club.OnPlayerBought();

        if (onTransferList) p.PutOnTransferList();
        else p.RemoveFromTransferList();

        return p;
    }

}