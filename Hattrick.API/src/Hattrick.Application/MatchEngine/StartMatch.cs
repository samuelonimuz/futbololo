using Domaincrafters.Application;
using Hattrick.Application.MatchEngine.Contracts;
using Hattrick.Domain.MatchEngine;
using Microsoft.Extensions.Logging;

namespace Hattrick.Application.MatchEngine;

public record StartMatchInput(Lineup TeamA, Lineup TeamB, bool RealTime = true);

public class StartMatch(
    IMatchSimulationService _matchEngine,
    ILogger<StartMatch> _logger
    ): IUseCase<StartMatchInput, Task<MatchResultResponse>>
{
    public async Task<MatchResultResponse> Execute(StartMatchInput input)
    {
        Console.WriteLine("[DEBUG] StartMatch use case executed");
        try
        {
            MatchResultResponse resultEvents = await _matchEngine.SimulateMatchAsync("demo match", input.TeamA, input.TeamB, input.RealTime);
            _logger.LogInformation("Match simulated successfully between Team A and Team B");
            return resultEvents;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
        
    }
}