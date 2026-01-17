using Aornis;
using Hattrick.Domain.Leagues;

namespace Hattrick.Domain.Seasons;

public interface ISeasonRepository
{
    Task<Optional<Season>> ByLeagueId(LeagueId id);
    Task Update(Season season);
}