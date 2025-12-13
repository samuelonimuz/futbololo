using Domaincrafters.Application;
using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Application.MatchEngine.Contracts;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.Matches;
using Hattrick.Domain.Players;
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
            IReadOnlyList<PlayerData> playersA = await query.Fetch(input.ClubIdA);
            
            foreach (PlayerData player in playersA)
            {
                Console.WriteLine($"Player A name: {player.FullName} club name: {player.CurrentClub.Name}");
            }
            
            // MatchResultResponse resultEvents = await _matchEngine.SimulateMatchAsync(Match.Create().Id, input.TeamA, input.TeamB, input.RealTime);
            _logger.LogInformation($"Match simulated successfully between {playersA.ElementAt(0).CurrentClub.Name} and Team B");
            return new();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
        
    }
}