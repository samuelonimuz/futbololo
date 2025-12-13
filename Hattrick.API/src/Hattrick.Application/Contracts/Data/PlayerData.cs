using Hattrick.Domain.Clubs;
using Hattrick.Domain.Players;

namespace Hattrick.Application.Contracts.Data;

public class PlayerData
{
    public required PlayerId Id { get; set; }
    public required string FullName { get; set; }
    public required ClubId CurrentClubId { get; set; }
    public ClubData CurrentClub { get; set; } = null!;
    public required int OverallRating { get; set; }
}