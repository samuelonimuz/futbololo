using Hattrick.Domain.Clubs;
using Hattrick.Domain.Matches;

namespace Hattrick.Domain.Services;

public interface IFixtureSchedulingService
{
    public List<Match> GenerateFixtures(List<ClubId> clubIds);
}