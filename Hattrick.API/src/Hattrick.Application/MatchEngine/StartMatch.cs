using Domaincrafters.Application;
using Hattrick.Application.Contracts.Data;
// using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Application.MatchEngine.Contracts;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.Matches;
using Hattrick.Domain.Players;
using Hattrick.Domain.World;
using Microsoft.Extensions.Logging;

namespace Hattrick.Application.MatchEngine;

public record StartMatchInput(string ClubIdA, string ClubIdB, bool RealTime);

public class StartMatch(
    IFindPlayersByClubIdQuery query,
    IMatchSimulationService _matchEngine,
    ILogger<StartMatch> _logger
    ): IUseCase<StartMatchInput, Task<MatchResultResponse>>
{
    public async Task<MatchResultResponse> Execute(StartMatchInput input)
    {
        Console.WriteLine("[DEBUG] StartMatch use case executed");
        try
        { 
            MatchId matchId = MatchId.Create();
            
            IReadOnlyList<PlayerData> playersA = await query.Fetch(input.ClubIdA);
            IReadOnlyList<PlayerData> playersB = await query.Fetch(input.ClubIdB);

            Console.WriteLine($"PlayerA1 Name: {playersA.First().FullName} | {playersA.First().Id}");
            
            // Club clubA = MapToClub(playersA?.ElementAt(0)?.CurrentClub);
            // Club clubB = MapToClub(playersB?.ElementAt(0)?.CurrentClub);
            //
            // Lineup lA = MapPlayerDataToLineup(playersA, ClubId.Create(input.ClubIdA), matchId);
            // Lineup lB = MapPlayerDataToLineup(playersB, ClubId.Create(input.ClubIdB), matchId);
            //
            // MatchResultResponse resultEvents = await _matchEngine.SimulateMatchAsync(matchId, clubA, clubB, lA, lB, input.RealTime);
            // _logger.LogInformation($"Match simulated successfully between {clubA.Name} and {clubB.Name} events: {resultEvents.Events.Count}");
            // return resultEvents;
            return new();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
        
    }

    // private Club MapToClub(ClubData clubData)
    // {
    //     // return Club.Create(
    //     //     clubData.Name,
    //     //     clubData.ShieldUrl,
    //     //     CountryId.Create(clubData.CountryId),
    //     //     LeagueId.Create(clubData.LeagueId),
    //     //     clubData.Tier,
    //     //     clubData.tShirtColor,
    //     //     clubData.StadiumName,
    //     //     clubData.IsBackgroundClub
    //     //     );
    // }
    
    // private Lineup MapPlayerDataToLineup(IReadOnlyList<PlayerData> players, ClubId clubId, MatchId matchId)
    // {
    //     // De eerste speler heeft de club data via Include
    //     var clubData = players.FirstOrDefault()?.CurrentClub;
    //     
    //     return new Lineup(
    //         LineupId.create(),
    //         matchId, // Je hebt deze nodig
    //         clubId,
    //         clubData?.Name ?? $"Team {clubId.Value[..6]}",
    //         clubData?.ShieldUrl ?? "https://example.com/default-logo.png",
    //         LineupProfileId.Create(),
    //         CreateLineupPlayers(players));
    // }
    //
    // private List<LineupPlayer> CreateLineupPlayers(IReadOnlyList<PlayerData> players)
    // {
    //     var lineupPlayers = new List<LineupPlayer>();
    //     
    //     // Posities voor 4-3-3
    //     var positions = new[] { "GK", "RB", "CB-R", "CB-L", "LB", "CM-R", "CM-C", "CM-L", "RW", "ST", "LW" };
    //     
    //     // Gebruik de natuurlijke positie van de speler of assign default
    //     for (int i = 0; i < Math.Min(players.Count, 11); i++)
    //     {
    //         PlayerData playerData = players[i];
    //         Player player = MapToplayer(players[i]);
    //         var position = GetPositionForPlayer(playerData, i, positions);
    //         
    //             // lineupPlayers.Add(LineupPlayer.Create(
    //             // player,
    //             // position,
    //             // player.ShirtNumber));
    //     }
    //     
    //     return lineupPlayers;
    // }
    //
    // private Player MapToplayer(PlayerData player)
    // {
    //     return Player.Create(
    //         player.FullName,
    //         player.FaceUrl,
    //         player.DateOfBirth,
    //         CountryId.Create(player.NationalityId),
    //         player.HeightCm,
    //         player.WeightKg,
    //         player.PreferredFoot,
    //         player.NaturalPosition,
    //         player.SecondaryPosition,
    //         ClubId.Create(player.CurrentClubId),
    //         player.OverallRating,
    //         player.ContractDurationSeasons,
    //         player.ContractStart,
    //         player.ContractEnd,
    //         player.MarketValue,
    //         player.ShirtNumber
    //         );
    // }
    //
    // private PlayerStats MapPlayerStats(PlayerStatsData? playerStats)
    // {
    //     return PlayerStats.Create(
    //         playerStats.Attacking,
    //         playerStats.Defending,
    //         playerStats.Passing,
    //         playerStats.Dribbling,
    //         playerStats.Pace,
    //         playerStats.Stamina,
    //         playerStats.Goalkeeping,
    //         playerStats.Mental
    //         );
    // }
    //
    // private string GetPositionForPlayer(PlayerData player, int index, string[] defaultPositions)
    // {
    //     // Probeer eerst de natuurlijke positie
    //     if (player.NaturalPosition != null)
    //     {
    //         return player.NaturalPosition.ToString() switch
    //         {
    //             "GK" => "GK",
    //             "RB" => "RB",
    //             "LB" => "LB", 
    //             "CB" => index == 2 ? "CB-R" : "CB-L",
    //             "CM" => index == 5 ? "CM-R" : index == 6 ? "CM-C" : "CM-L",
    //             "ST" => "ST",
    //             "RW" => "RW",
    //             "LW" => "LW",
    //             _ => defaultPositions[Math.Min(index, defaultPositions.Length - 1)]
    //         };
    //     }
    //     
    //     // Fallback naar default positie
    //     return defaultPositions[Math.Min(index, defaultPositions.Length - 1)];
    // }
}