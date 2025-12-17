namespace Hattrick.Application.SquadDashboard;

public record ManagerData
{
    public ManagerData(string id, string displayName, IEnumerable<string> titles, string status, string currentClubId)
    {
        Id = id;
        DisplayName = displayName;
        Titles = titles;
        Status = status;
        this.CurrentClubId = currentClubId;
    }
    public string Id { get; init; }
    public string DisplayName { get; init; }
    public IEnumerable<string> Titles { get; init; }
    public string Status { get; init; }
    public string CurrentClubId { get; init; }
}