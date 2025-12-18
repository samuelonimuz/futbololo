using Domaincrafters.Domain;
using System;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.World;

namespace Hattrick.Domain.Authentication;

public sealed class ManagerId(string? id = "") : UuidEntityId(id)
{
    public static ManagerId Create(string id = "") => new ManagerId(id);
}

public enum Status
{
    Hired,
    Jobless
}

public class Manager : Entity<ManagerId>
{
    public UserId UserId { get; private set; }
    public string DisplayName { get; private set; }

    // Country is a Value Object
    public Country Nationality { get; private set; } = default!;

    public List<string> Titles { get; private set; } = new();
    public Status Status { get; private set; }

    public string? ProfilePictureUrl { get; private set; }

    public LeagueId? CurrentLeagueId { get; private set; } = null;
    public ClubId? CurrentClubId { get; private set; } = null;

    private Manager() : base(default!) { } // EF

    private Manager(
        ManagerId id,
        UserId userId,
        string displayName,
        Country nationality,
        List<string> titles,
        Status status,
        string? profilePictureUrl = null,
        LeagueId? leagueId = null,
        ClubId? clubId = null
    ) : base(id)
    {
        UserId = userId;
        DisplayName = displayName;
        Nationality = nationality;
        Titles = titles;
        Status = status;
        ProfilePictureUrl = profilePictureUrl;
        CurrentLeagueId = leagueId;
        CurrentClubId = clubId;
    }

    public static Manager Create(
        UserId userId,
        string displayName,
        Country nationality,
        string? profilePictureUrl = null
    )
    {
        var manager = new Manager(
            ManagerId.Create(),
            userId,
            displayName,
            nationality,
            titles: new List<string>(),
            status: Status.Jobless,
            profilePictureUrl: profilePictureUrl
        );

        manager.ValidateState();
        return manager;
    }

    public void SelectLeague(LeagueId leagueId)
    {
        if (leagueId is null) throw new ArgumentNullException(nameof(leagueId));
        if (CurrentClubId is not null)
            throw new InvalidOperationException("Cannot change league after choosing a club.");

        CurrentLeagueId = leagueId;
    }

    public void ChooseClub(ClubId clubId)
    {
        if (clubId is null) throw new ArgumentNullException(nameof(clubId));
        if (CurrentLeagueId is null)
            throw new InvalidOperationException("You must select a league before choosing a club.");

        CurrentClubId = clubId;
        // keep Jobless until contract is signed (or change here if you prefer)
    }

    public override void ValidateState()
    {
        if (string.IsNullOrWhiteSpace(DisplayName))
            throw new InvalidOperationException("Display name cannot be empty.");

        if (Nationality is null)
            throw new InvalidOperationException("Nationality is required.");

        if (Titles is null)
            throw new InvalidOperationException("Titles cannot be null.");

        if (!Enum.IsDefined(typeof(Status), Status))
            throw new InvalidOperationException("Status is not valid.");
    }
}