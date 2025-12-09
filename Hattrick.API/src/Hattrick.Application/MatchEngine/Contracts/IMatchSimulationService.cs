using Hattrick.Domain.MatchEngine;

namespace Hattrick.Application.MatchEngine.Contracts;

public interface IMatchSimulationService
{
    Task<MatchResultResponse> SimulateMatchAsync(string matchId, Lineup lineupA, Lineup lineupB, bool realTime = true);
    
}