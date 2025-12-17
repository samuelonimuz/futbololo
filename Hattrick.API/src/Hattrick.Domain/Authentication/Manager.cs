using Domaincrafters.Domain;
using System;
using Hattrick.Domain.Clubs;

namespace Hattrick.Domain.Authentication;

public sealed class ManagerId(string? id = "") : UuidEntityId(id)
{
    public static ManagerId Create(string id = "") => new ManagerId(id);
}

public class Manager : Entity<ManagerId>
{
    public UserId UserId { get; set; }
    public string DisplayName { get; private set; }
    public List<string> Titles { get; private set; }
    public Status Status { get; private set; }
    public ClubId? CurrentClubId { get; private set; } = null;
    
    private Manager() : base(default!)
    {
        // Leeg voor EF Core
    }

    private Manager(ManagerId id, UserId userId, string displayName, List<string> titles, Status status, ClubId? currentClub = null) : base(id)
    {
        UserId = userId;
        DisplayName = displayName;
        Titles = titles;
        Status = status;
        CurrentClubId = currentClub;
    } 

    protected internal static Manager Create(UserId userId, string displayName, List<string> titles, Status status, ClubId? currentClubId = null)
    {
        ManagerId id = ManagerId.Create();
        Manager manager = new Manager(id, userId, displayName, titles, status, currentClubId);

        manager.ValidateState();

        return manager;
    }

    public override void ValidateState()
    {
        EnsureValidDisplayName();
        EnsureValidTitles();
        EnsureValidStatus();
    }
    
    private void EnsureValidDisplayName()
    {
        if (string.IsNullOrWhiteSpace(DisplayName))
        {
            throw new InvalidOperationException("Display name cannot be empty.");
        }
    }
    private void EnsureValidTitles()
    {
        if (Titles == null)
        {
            throw new InvalidOperationException("Titles cannot be empty.");
        }
    }
    private void EnsureValidStatus()
    {
        if (!Enum.IsDefined(typeof(Status), Status))
        {
            throw new InvalidOperationException("Status is not valid.");
        }
    }
}

public enum Status
{
    Hired,
    Jobless
}