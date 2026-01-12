using Hattrick.Domain.Matches;

namespace Hattrick.Application.Contracts.Data;

public class SeasonData
{
    public string Id { get; set; } = string.Empty;
    public string LeagueId { get; set; } = string.Empty;
    public int StartYear { get; set; }
    public List<MatchId> Fixtures { get; set; } = new();
    public List<TableEntryData> TableEntries { get; set; } = new();

}