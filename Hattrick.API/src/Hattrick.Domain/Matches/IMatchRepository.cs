using Aornis;
using Domaincrafters.Domain;
using Hattrick.Domain.Authentication;

namespace Hattrick.Domain.Matches;

public interface IMatchRepository : IRepository<Match, MatchId>
{
    Task<Optional<List<Match>>> AllMatchesByRoundNumber(int roundNumber, MatchId excludeId);
}