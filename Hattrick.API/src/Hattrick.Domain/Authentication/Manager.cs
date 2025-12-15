using Domaincrafters.Domain;
using System;

namespace Hattrick.Domain.Authentication;

public class ManagerId(string? id = "") : UuidEntityId(id);
public enum Status
{
    hired,
    jobless
}

public class Manager : Entity<ManagerId>
{
    public UserId UserId { get; private set; }
    public User User { get; private set; } = null!;
    public string DisplayName { get; private set; }
    public List<string> Titles { get; private set; }
    public Status Status { get; private set; }
    public DateTime CreatedAt = DateTime.UtcNow;
    public string currentClubId { get; private set; } = "";

    private Manager(ManagerId managerId, UserId userId, string displayName, List<string> titles, Status status, string currentClub) : base(managerId)
    {
        UserId = userId;
        DisplayName = displayName;
        Titles = titles;
        Status = status;
        currentClubId = currentClub;
    }
    // Parameterless constructor for EF
    public Manager() : base(new ManagerId())
    {
        Titles = new List<string>();
        DisplayName = string.Empty;
        Status = Status.jobless;
        currentClubId = string.Empty;
    }

    protected internal static Manager Create(UserId userId, string displayName, List<string> titles, Status status, string currentClubId) 
    {
        Manager manager = new Manager(new ManagerId(),userId, displayName, titles, status, currentClubId);

        manager.ValidateState();

        return manager;
    }

    public override void ValidateState()
    {
        EnsureValidDisplayName();
        EnsureValidTitles();
        EnsureValidStatus();
        EnsureValidUserId();
    }
    private void EnsureValidUserId()
    {
        if (UserId == null)
        {
            throw new InvalidOperationException("UserId cannot be null.");
        }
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
        if (Titles == null || Titles.Count == 0)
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