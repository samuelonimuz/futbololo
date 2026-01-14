using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Domain.Clubs;

namespace Hattrick.UnitTests.Shared;

public class DefaultMockFindClubWithPlayersByIdQuery : IFindClubWithPlayersByIdQuery
{
    public List<string> QueriedClubIds { get; } = new();
    public Exception? ThrowOnFetch { get; set; }

    private readonly Dictionary<string, ClubData> _clubStore = new();

    public Task<ClubData?> Fetch(string clubId)
    {
        if (ThrowOnFetch is not null)
            throw ThrowOnFetch;

        QueriedClubIds.Add(clubId);
        
        if (_clubStore.TryGetValue(clubId, out var clubData))
        {
            return Task.FromResult<ClubData?>(clubData);
        }

        // Return null when not found rather than throw - callers expect nullable result
        return Task.FromResult<ClubData?>(null);
    }

    public void AddClubData(string clubId, ClubData clubData)
    {
        _clubStore[clubId] = clubData;
    }
}
