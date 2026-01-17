using Hattrick.Domain.Clubs;
using Hattrick.Domain.Finances;
using Hattrick.Domain.Players;
using Hattrick.Domain.Shared;

namespace Hattrick.UnitTests.Domain.Players;

public static class PlayerTestHelpers
{
    public static PlayerInformation CreateValidPlayerInformation(
        string? fullName = "Test Player",
        string? faceUrl = "https://example.com/face.png",
        DateOnly? dateOfBirth = null,
        Country? nationality = null,
        int? heightCm = 180,
        int? weightKg = 75,
        PreferredFoot preferredFoot = PreferredFoot.Right,
        PlayerPosition naturalPosition = PlayerPosition.CM,
        PlayerPosition? secondaryPosition = PlayerPosition.CAM)
    {
        var dob = dateOfBirth ?? new DateOnly(2002, 3, 10);
        var nat = nationality ?? Country.Create("Belgium", "BE");
        var fn = fullName ?? "Test Player";
        var fu = faceUrl ?? "https://example.com/face.png";

        return PlayerInformation.Create(
            fullName: fn,
            faceUrl: fu,
            dateOfBirth: dob,
            nationality: nat,
            heightCm: heightCm,
            weightKg: weightKg,
            preferredFoot: preferredFoot,
            naturalPosition: naturalPosition,
            secondaryPosition: secondaryPosition
        );
    }

    public static Player CreateValidPlayerWithInformation(
        PlayerInformation? information = null,
        PlayerId? playerId = null,
        ClubId? clubId = null,
        int trainingLevel = 1,
        int overallRating = 75,
        int shirtNumber = 10,
        DateOnly? contractStart = null,
        DateOnly? contractEnd = null,
        bool isOnTransferList = false,
        Money? marketValue = null,
        PlayerStats? stats = null)
    {
        var id = playerId ?? PlayerId.Create(Guid.NewGuid().ToString());
        var cid = clubId ?? ClubId.Create(Guid.NewGuid().ToString());
        var info = information ?? CreateValidPlayerInformation();
        var start = contractStart ?? new DateOnly(2025, 7, 1);
        var end = contractEnd ?? new DateOnly(2027, 6, 30);
        var playerStats = stats ?? PlayerStats.Create(60, 55, 70, 65, 72, 68, 10, 60);

        return Player.CreateWithStats(
            playerId: id,
            information: info,
            currentClubId: cid,
            overallRating: overallRating,
            contractDurationSeasons: 2,
            contractStart: start,
            contractEnd: end,
            marketValue: marketValue ?? new Money(1_000_000m, "EUR"),
            shirtNumber: shirtNumber,
            stats: playerStats,
            trainingLevel: trainingLevel,
            isOnTransferList: isOnTransferList
        );
    }

    public static Player CreatePlayerForPosition(
        PlayerPosition position,
        int overallRating = 75,
        int shirtNumber = 10)
    {
        var information = CreateValidPlayerInformation(naturalPosition: position);
        return CreateValidPlayerWithInformation(
            information: information,
            overallRating: overallRating,
            shirtNumber: shirtNumber
        );
    }

    public static Player CreateGoalkeeper(int overallRating = 75, int shirtNumber = 1)
    {
        return CreatePlayerForPosition(PlayerPosition.GK, overallRating, shirtNumber);
    }

    public static Player CreateDefender(int overallRating = 75, int shirtNumber = 2)
    {
        return CreatePlayerForPosition(PlayerPosition.CB, overallRating, shirtNumber);
    }

    public static Player CreateMidfielder(int overallRating = 75, int shirtNumber = 8)
    {
        return CreatePlayerForPosition(PlayerPosition.CM, overallRating, shirtNumber);
    }

    public static Player CreateAttacker(int overallRating = 75, int shirtNumber = 9)
    {
        return CreatePlayerForPosition(PlayerPosition.ST, overallRating, shirtNumber);
    }
}
