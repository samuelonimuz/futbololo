using Domaincrafters.Application;
using Hattrick.Application.Contracts.Data;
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
            
            Club clubHome = MapToClub(clubHomeData, input.lineupHome);
            Club clubAway = MapToClub(clubAwayData, input.lineupAway);
            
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

    private Club MapToClub(ClubData clubData, Lineup lineup)
    {
        return Club.CreateForMatch(
            name: clubData.Name,
            shieldUrl: clubData.ShieldUrl,
            leagueId: LeagueId.Create(clubData.LeagueId),
            tier: clubData.Tier,
            tShirtColor: clubData.tShirtColor,
            stadiumName: clubData.StadiumName,
            isBackgroundClub: clubData.IsBackgroundClub,
            currentLineup: lineup,
            clubId: ClubId.Create(clubData.Id),
            finances: ClubFinances.Create(clubData.Balance, clubData.TransferBudget, clubData.WageBudget),
            seasonGoal: clubData.SeasonGoal
        );
    }
}