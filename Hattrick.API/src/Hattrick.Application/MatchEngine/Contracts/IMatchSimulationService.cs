
using Hattrick.Domain.Clubs;
using Hattrick.Domain.Matches;

namespace Hattrick.Application.MatchEngine.Contracts;

public interface IMatchSimulationService
{
    Task<MatchResultResponse> SimulateMatchAsync(MatchId matchId, Club clubHome, Club clubAway, Lineup lineupA, Lineup lineupB, bool realTime = true);
    
}