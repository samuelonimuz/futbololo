
using Hattrick.Domain.Matches;

namespace Hattrick.Application.MatchEngine.Contracts;

public interface IMatchSimulationService
{
    Task<MatchResultResponse> SimulateMatchAsync(Match match, Lineup lineupA, Lineup lineupB, bool realTime = true);
    
}