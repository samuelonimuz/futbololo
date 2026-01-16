using Hattrick.Application.MatchEngine.Contracts;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.Matches;

namespace Hattrick.UnitTests.Shared;

public class DefaultMockMatchSimulationService : IMatchSimulationService
{
    public List<(MatchId MatchId, Club HomeClub, Club AwayClub, bool IsRealTime)> SimulationRequests { get; } = new();
    public Exception? ThrowOnSimulate { get; set; }

    private readonly Dictionary<string, MatchResultResponse> _simulationResults = new();

    public Task<MatchResultResponse> SimulateMatchAsync(MatchId matchId, Club homeClub, Club awayClub, bool isRealTime)
    {
        if (ThrowOnSimulate is not null)
            throw ThrowOnSimulate;

        SimulationRequests.Add((matchId, homeClub, awayClub, isRealTime));

        if (_simulationResults.TryGetValue(matchId.Value, out var result))
        {
            return Task.FromResult(result);
        }

        // Default result if none configured (EventType, Minute, MatchId, Data)
        var defaultResult = new MatchResultResponse
        {
            Events = new List<MatchEventDto>
            {
                new MatchEventDto("Start", 0, matchId.Value, new Dictionary<string, object>()),
                new MatchEventDto("End", 89, matchId.Value, new Dictionary<string, object> { ["homeScore"] = 1, ["awayScore"] = 1 })
            },
            RoundNumber = 1
        };

        return Task.FromResult(defaultResult);
    }

    public void SetSimulationResult(MatchId matchId, MatchResultResponse result)
    {
        _simulationResults[matchId.Value] = result;
    }
}
