using System.Diagnostics.CodeAnalysis;
using Hattrick.Domain.Clubs;
using Hattrick.Domain.Matches;

namespace Hattrick.Domain.Services;

public interface IFixtureSchedulingService
{
    [ExcludeFromCodeCoverage]
    public static List<Match> GenerateFixtures(List<ClubId> clubIds)
    {
        throw new NotImplementedException();
    }
}