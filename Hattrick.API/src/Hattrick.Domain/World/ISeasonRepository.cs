using Aornis;

namespace Hattrick.Domain.World;

public interface ISeasonRepository
{
    Task<Optional<Season>> ByLeagueId(LeagueId id);
    Task Update(Season season);
}