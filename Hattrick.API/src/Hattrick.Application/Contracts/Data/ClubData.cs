using Hattrick.Domain.Clubs;
using Hattrick.Domain.World;

namespace Hattrick.Application.Contracts.Data;

public class ClubData
{
    public required ClubId Id { get; set; }
    public required string Name { get; set; }
    public required string ShieldUrl { get; set; }
    public required CountryId CountryId { get; set; }
    public required LeagueId LeagueId { get; set; }
    public required Tier Tier { get; set; }
    public required string tShirtColor { get; set; }
    public required int PlayerCount { get; set; }
    public required string StadiumName { get; set; }
    public required bool IsBackgroundClub { get; set; }
        
    // Navigation property (optional)
    public ICollection<PlayerData> Players { get; set; } = new List<PlayerData>();
}