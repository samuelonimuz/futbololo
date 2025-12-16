using Domaincrafters.Domain;
using System;
using Hattrick.Domain.Clubs;

namespace Hattrick.Domain.Authentication;

public enum Status
{
    hired,
    jobless
}

public class Manager
{
    public string DisplayName { get; private set; }
    public List<string> Titles { get; private set; }
    public Status Status { get; private set; }
    public ClubId? CurrentClubId { get; private set; } = null;

    private Manager(string displayName, List<string> titles, Status status, ClubId? currentClub = null)
    {
        DisplayName = displayName;
        Titles = titles;
        Status = status;
        CurrentClubId = currentClub;
    }

    protected internal static Manager Create(string displayName, List<string> titles, Status status, ClubId? currentClubId = null) 
    {
        Manager manager = new Manager(displayName, titles, status, currentClubId);

        manager.ValidateState();

        return manager;
    }

    public void ValidateState()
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