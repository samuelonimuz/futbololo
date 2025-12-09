using Domaincrafters.Application;
using Hattrick.Application.MatchEngine.Contracts;
using Hattrick.Domain.MatchEngine;
using Microsoft.Extensions.Logging;

namespace Hattrick.Application.MatchEngine;

public record StartMatchInput(Lineup TeamA, Lineup TeamB);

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
            var resultEvents = await _matchEngine.SimulateMatchAsync("demo match", input.TeamA, input.TeamB);
            _logger.LogInformation("Match simulated successfully between Team A and Team B");
            return new MatchResultResponse(Task.FromResult(resultEvents).Result.Events);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
        
    }
}