namespace Hattrick.Application.Contracts.Data;

public record ManagerData
{
    public string? Id { get; init; }
    public string? DisplayName { get; init; }
    public IEnumerable<string>? Titles { get; init; }
    public string? Status { get; init; }
    public string? CurrentClubId { get; init; }
    public string? CurrentLeagueId { get; init; }
}