using Hattrick.Domain.Clubs;

namespace Hattrick.Application.Contracts.Data;

public class ClubData
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required string ShieldUrl { get; init; }
    public required string CountryCode { get; init; }
    public required string LeagueId { get; init; }
    public required Tier Tier { get; init; }
    public required string tShirtColor { get; init; }
    public required int PlayerCount { get; init; }
    public required string StadiumName { get; init; }
    public required bool IsBackgroundClub { get; init; }
    public required List<PlayerData> Players { get; init; }
}