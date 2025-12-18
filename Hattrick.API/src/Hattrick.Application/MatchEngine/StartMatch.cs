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

public sealed record StartMatchInput(string ClubIdA, string ClubIdB, Lineup lineupHome, Lineup lineupAway, bool RealTime);

public sealed class StartMatch(
    IFindClubWithPlayersByIdQuery query,
    IMatchSimulationService matchSimulationService,
    ILogger<StartMatch> logger
    ): IUseCase<StartMatchInput, Task<MatchResultResponse>>
{
    public async Task<MatchResultResponse> Execute(StartMatchInput input)
    {
        logger.LogInformation("StartMatch Use Case Invoked");
        try
        { 
            // TODO: add match logic
            MatchId matchId = MatchId.Create();
            
            ClubData clubHomeData = await query.Fetch(input.ClubIdA) ?? throw new ArgumentException($"Club with id {input.ClubIdA} not found.");
            ClubData clubAwayData = await query.Fetch(input.ClubIdB) ?? throw new ArgumentException($"Club with id {input.ClubIdB} not found.");
            
            Club clubHome = MapToClub(clubHomeData);
            Club clubAway = MapToClub(clubAwayData);
            
            logger.LogInformation($"Match ({matchId}) starting: {clubHome.Name} -vs- {clubAway.Name}");
            
            MatchResultResponse resultEvents = await matchSimulationService.SimulateMatchAsync(matchId, clubHome, clubAway, input.RealTime);
            
            logger.LogInformation($"Match simulated successfully between {clubHome.Name} and {clubAway.Name} events: {resultEvents.Events.Count}");
            
            return resultEvents;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
        
    }

    private Club MapToClub(ClubData clubData)
    {
        return Club.Create(
            clubData.Name,
            clubData.ShieldUrl,
            LeagueId.Create(clubData.LeagueId),
            clubData.Tier,
            clubData.tShirtColor,
            clubData.StadiumName,
            clubData.IsBackgroundClub,
            MapToLineup(clubData.Players),
            ClubId.Create(clubData.Id)
            );
    }

    private Lineup MapToLineup(List<PlayerData>? clubDataPlayers)
    {
        if (clubDataPlayers == null) throw new ArgumentException("No players found.");

        List<LineupPlayer> players = new();
        foreach (PlayerData playerData in clubDataPlayers)
        {
            players.Add(MapToLineupPlayer(playerData));
            if (players.Count >= 11) break;
        }    
        
        return Lineup.Create(
            "Demo Name",
            "foto url",
            players
            );
    }

    private LineupPlayer MapToLineupPlayer(PlayerData data)
    {
        return LineupPlayer.Create(
            data.FullName,
            data.NaturalPosition,
            data.ShirtNumber,
            MapToPlayerStats(data.Stats)
            );
    }

    private PlayerStats MapToPlayerStats(PlayerStatsData? data)
    {
        if  (data == null) throw new ArgumentException("No player stats found.");

        return PlayerStats.Create(
            data.Attacking,
            data.Defending,
            data.Passing,
            data.Dribbling,
            data.Pace,
            data.Stamina,
            data.Goalkeeping,
            data.Mental
            );
    }
}