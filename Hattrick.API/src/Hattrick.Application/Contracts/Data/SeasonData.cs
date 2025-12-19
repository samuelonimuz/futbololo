using Hattrick.Domain.Matches;

namespace Hattrick.Application.Contracts.Data;

public class SeasonData
{
    public string Id { get; set; }
    public string LeagueId { get; set; }
    public int StartYear { get; set; }
    public List<MatchId> Fixtures { get; set; }
    public List<TableEntryData> TableEntries { get; set; }
    
}