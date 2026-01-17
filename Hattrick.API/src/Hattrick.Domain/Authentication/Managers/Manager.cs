using Domaincrafters.Domain;
using Hattrick.Domain.Authentication.Users;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.Leagues;
using Hattrick.Domain.Shared;

namespace Hattrick.Domain.Authentication.Managers;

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
    
    //for future implementation, e.g., "Premier League Winner 2023", "FA Cup Winner 2022"
    public List<string> Titles { get; private set; } = new();
    public Status Status { get; private set; }
    public string? ProfilePictureUrl { get; private set; }
    
    // Makes querying easier, though not strictly necessary
    public LeagueId? CurrentLeagueId { get; private set; }
    public ClubId? CurrentClubId { get; private set; }
    
    private Manager() : base(default!) { } // EF

    // No time to create a builder pattern for this (too many parameters)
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

    public void SignContract(LeagueId leagueId, ClubId clubId)
    {
        if (leagueId is null) throw new ArgumentNullException(nameof(leagueId));
        if (clubId is null) throw new ArgumentNullException(nameof(clubId));

        if (Status == Status.Hired)
            throw new InvalidOperationException("Manager is already hired.");
        
        CurrentClubId = clubId;
        CurrentLeagueId = leagueId;
        Status = Status.Hired;
        
    }
    
    public void EnsureHired()
    {
        if (Status != Status.Hired) throw new InvalidOperationException("Manager is not hired.");
        if (CurrentClubId is null) throw new InvalidOperationException("Manager has no current club.");
    }

    public override void ValidateState()
    {
        if (string.IsNullOrWhiteSpace(UserId.ToString()))
            throw new InvalidOperationException("UserId cannot be null.");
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