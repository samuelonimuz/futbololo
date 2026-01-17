using Aornis;
using System.Linq;
using System.Text;
using Domaincrafters.Application;
using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Application.MatchEngine.Contracts;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.Leagues;
using Hattrick.Domain.Matches;
using Hattrick.Domain.Players;
using Hattrick.Domain.Seasons;
using Microsoft.Extensions.Logging;

namespace Hattrick.Application.MatchEngine;

public sealed record StartMatchInput(string ClubIdA, string ClubIdB, Lineup? LineupHome, Lineup? LineupAway, string MatchId, bool RealTime);

public sealed class StartMatch(
    IMatchRepository matchRepository,
    ISeasonRepository seasonRepository,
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
            MatchId matchIdLive = MatchId.Create(input.MatchId);

            MatchResultResponse liveMatchResults = await SimulateLiveMatch(input, matchIdLive);

            Optional<List<Match>> otherMatches = await matchRepository.AllMatchesByRoundNumber(liveMatchResults.RoundNumber, matchIdLive);
            if (!otherMatches.HasValue) throw new ArgumentException($"No matches found for round number {liveMatchResults.RoundNumber}.");
            logger.LogInformation(new StringBuilder().Append(otherMatches.Value.Count)
                .Append(" have been played this leg")
                .ToString());
            await SimulateOtherMatches(otherMatches.Value);
            await UpdateStandings(otherMatches, liveMatchResults);
            await uow.Do();

            return liveMatchResults;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }

    }
    
    // not allowed according to DDD rules, but making a domain event at the moment will take too long
    // not allow because there is more than one transaction in one usecase
    // ideally we should build an in memory event bus to handle domain events across multiple aggregates within a single use case
    private async Task UpdateStandings(Optional<List<Match>> playedMatches, MatchResultResponse ownMatchResult)
    {
        var matchesByLeague = GroupMatchesByLeague(playedMatches, ownMatchResult).Result;

        foreach (var leagueGroup in matchesByLeague)
        {
            var leagueMatches = leagueGroup.Value;
            
            await ProcessLeagueStandings(leagueMatches);
        }
    }

    private async Task ProcessLeagueStandings(List<Match> leagueMatches)
    {
        var firstMatchInLeague = leagueMatches.First();
        var clubData = await query.Fetch(firstMatchInLeague.HomeClubId.Value);
        var seasonDetails = await seasonRepository.ByLeagueId(LeagueId.Create(clubData.LeagueId));
        
        if (!seasonDetails.HasValue)
        {
            logger.LogWarning(new StringBuilder().Append("No season found for league ")
                .Append(clubData.LeagueId)
                .ToString());
            return;
        }
        
        var clubIdsFromMatches = leagueMatches
            .SelectMany(m => new ClubId[] { m.HomeClubId, m.AwayClubId })
            .Distinct();
        
        seasonDetails.Value.RegisterClubs(clubIdsFromMatches);
        seasonDetails.Value.ProcessLegResults(leagueMatches);
        
        await seasonRepository.Update(seasonDetails.Value);
    }

    private async Task<Dictionary<string, List<Match>>> GroupMatchesByLeague(Optional<List<Match>> playedMatches, MatchResultResponse ownMatchResult)
    {
        var matchesByLeague = new Dictionary<string, List<Match>>();
        
        var allMatches = new List<Match>(playedMatches.Value);
        var ownMatchId = ownMatchResult.Events.First().MatchId;
        var ownMatch = (await matchRepository.ById(MatchId.Create(ownMatchId))).Value;
        allMatches.Add(ownMatch);
        
        foreach (var match in allMatches)
        {
            var homeClub = await query.Fetch(match.HomeClubId.Value);
            var leagueId = homeClub.LeagueId;
            
            if (!matchesByLeague.ContainsKey(leagueId))
            {
                matchesByLeague[leagueId] = new List<Match>();
            }
            matchesByLeague[leagueId].Add(match);
        }

        return matchesByLeague;
    }
    private async Task SimulateOtherMatches(List<Match> otherMatchesValue)
    {
        foreach (Match match in otherMatchesValue)
        {
            if (match == null || match.IsPlayed) throw new ArgumentException($"Match is already played!");
            
            ClubData clubHomeData = await query.Fetch(match.HomeClubId.Value) ?? throw new ArgumentException($"Club with id {match.HomeClubId.Value} not found.");
            ClubData clubAwayData = await query.Fetch(match.AwayClubId.Value) ?? throw new ArgumentException($"Club with id {match.AwayClubId.Value} not found.");
            
            Club clubHome = MapToClub(clubHomeData, null);
            Club clubAway = MapToClub(clubAwayData, null);
            
            logger.LogInformation(new StringBuilder().Append("Match (")
                .Append(match.Id.Value)
                .Append(") starting: ")
                .Append(clubHome.Name)
                .Append(" -vs- ")
                .Append(clubAway.Name)
                .ToString());
            
            MatchResultResponse result =
                await matchSimulationService.SimulateMatchAsync(match.Id, clubHome, clubAway, false);
            result.RoundNumber = match.RoundNumber;
            MatchEventDto endData = result.Events.Last();
            
            match.UpdateAfterPlayed((int)endData.Data["homeScore"], (int)endData.Data["awayScore"]);
        
            await matchRepository.Save(match);
        }
    }

    private async Task<MatchResultResponse> SimulateLiveMatch(StartMatchInput input, MatchId matchId)
    {
        Match? match = (await matchRepository.ById(matchId)).HasValue ? (await matchRepository.ById(matchId)).Value : null;
        if (match == null || match.IsPlayed) throw new ArgumentException($"Match not found ({matchId}) or match is already played!");
            
        ClubData clubHomeData = await query.Fetch(input.ClubIdA) ?? throw new ArgumentException($"Club with id {input.ClubIdA} not found.");
        ClubData clubAwayData = await query.Fetch(input.ClubIdB) ?? throw new ArgumentException($"Club with id {input.ClubIdB} not found.");
            
        Club clubHome = MapToClub(clubHomeData, input.LineupHome);
        Club clubAway = MapToClub(clubAwayData, input.LineupAway);
            
        logger.LogInformation(new StringBuilder().Append("Match (")
            .Append(match.Id.Value)
            .Append(") starting: ")
            .Append(clubHome.Name)
            .Append(" -vs- ")
            .Append(clubAway.Name)
            .ToString());

        MatchResultResponse result =
            await matchSimulationService.SimulateMatchAsync(matchId, clubHome, clubAway, input.RealTime);
        result.RoundNumber = match.RoundNumber;
        
        MatchEventDto endData = result.Events.Last();
        match.UpdateAfterPlayed((int)endData.Data["homeScore"], (int)endData.Data["awayScore"]);
        
        await matchRepository.Save(match);

        return result;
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
            finances: ClubFinances.Create(clubData.Balance, clubData.TransferBudget, clubData.WageBudget),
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
                playerData.Information.FullName,
                playerData.Information.NaturalPosition,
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