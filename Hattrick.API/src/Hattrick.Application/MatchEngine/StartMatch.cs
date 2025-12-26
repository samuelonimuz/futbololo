using Aornis;
using Domaincrafters.Application;
using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Application.MatchEngine.Contracts;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.Matches;
using Hattrick.Domain.Matches.MatchEvents;
using Hattrick.Domain.Players;
using Hattrick.Domain.World;
using Microsoft.Extensions.Logging;

namespace Hattrick.Application.MatchEngine;

public sealed record StartMatchInput(string ClubIdA, string ClubIdB, Lineup? LineupHome, Lineup? LineupAway, string MatchId, bool RealTime);

public sealed class StartMatch(
    IMatchRepository matchRepository,
    IUnitOfWork uow,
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
            // TODO: dont forget to update match in database
            MatchId matchId = MatchId.Create(input.MatchId);

            Match? match = (await matchRepository.ById(matchId)).HasValue ? (await matchRepository.ById(matchId)).Value : null;
            if (match == null || match.IsPlayed) throw new ArgumentException($"Match not found ({matchId}) or match is already played!");
            
            ClubData clubHomeData = await query.Fetch(input.ClubIdA) ?? throw new ArgumentException($"Club with id {input.ClubIdA} not found.");
            ClubData clubAwayData = await query.Fetch(input.ClubIdB) ?? throw new ArgumentException($"Club with id {input.ClubIdB} not found.");
            
            Club clubHome = MapToClub(clubHomeData, input.LineupHome);
            Club clubAway = MapToClub(clubAwayData, input.LineupAway);
            
            logger.LogInformation($"Match ({matchId}) starting: {clubHome.Name} -vs- {clubAway.Name}");

            // TODO: make sure match can only start if not yet played
            MatchResultResponse resultEvents = await matchSimulationService.SimulateMatchAsync(matchId, clubHome, clubAway, input.RealTime);
            
            logger.LogInformation($"Match simulated successfully between {clubHome.Name} and {clubAway.Name} events: {(input.RealTime ? "NYI for real time" : resultEvents.Events.Count)}");

            MatchEventDto endData = resultEvents.Events.Last();

            match.UpdateAfterPlayed((int)endData.Data["homeScore"], (int)endData.Data["awayScore"]);
            
            await matchRepository.Save(match);
            await uow.Do();
            
            return resultEvents;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
        
    }

    private Club MapToClub(ClubData clubData, Lineup? lineup)
    {
        lineup ??= GenerateLinup(clubData);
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
            finances: ClubFinances.Create(clubData.TransferBudget, clubData.WageBudget),
            seasonGoal: clubData.SeasonGoal
        );
    }

    private Lineup GenerateLinup(ClubData clubData)
    {
        List<LineupPlayer> players = new();
        for (int i = 0; i < 11; i++)
        {
            PlayerData playerData = clubData.Players![i];
            PlayerStatsData statsData = playerData.Stats!;
            LineupPlayer p = LineupPlayer.Create(
                playerData.FullName,
                playerData.NaturalPosition,
                playerData.ShirtNumber,
                PlayerStats.Create(
                    statsData.Attacking,
                    statsData.Defending,
                    statsData.Passing,
                    statsData.Dribbling,
                    statsData.Pace,
                    statsData.Stamina,
                    statsData.Goalkeeping,
                    statsData.Mental
                    )
            );
            players.Add(p);
        }

        return Lineup.Create(
            clubData.Name,
            clubData.ShieldUrl,
            players);
    }
}