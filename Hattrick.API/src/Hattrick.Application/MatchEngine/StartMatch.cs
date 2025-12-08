using Domaincrafters.Application;
using Hattrick.Application.MatchEngine.Contracts;
using Hattrick.Application.Shared;
using Hattrick.Domain.MatchEngine;
using Microsoft.Extensions.Logging;

namespace Hattrick.Application.MatchEngine;

public record StartMatchRequest(Lineup TeamA, Lineup TeamB);

public class StartMatch(ILogger<StartMatch> _logger): IUseCase<StartMatchRequest, Task<MatchResultResponse>>
{
    public async Task<MatchResultResponse> Execute(StartMatchRequest input)
    {
        Console.WriteLine("[DEBUG] StartMatch use case executed");
        try
        {
            Domain.MatchEngine.MatchEngine engine = new Domain.MatchEngine.MatchEngine(new MatchSimulationConfig());
            var resultEvents = await engine.SimulateMatch(input.TeamA, input.TeamB);
            _logger.LogInformation("Match simulated successfully between Team A and Team B");
            return new MatchResultResponse(resultEvents);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
        
    }
}