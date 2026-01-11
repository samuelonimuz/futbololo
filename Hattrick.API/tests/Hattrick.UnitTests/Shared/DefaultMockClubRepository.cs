using Aornis;
using Hattrick.Domain.Clubs;

namespace Hattrick.UnitTests.Shared;

public sealed class DefaultMockClubRepository : IClubRepository
{
    public List<Club> SavedClubs { get; } = new();
    public List<Club> UpdatedClubs { get; } = new();
    public List<Club> RemovedClubs { get; } = new();

    public Exception? ThrowOnFindById { get; set; }
    public Exception? ThrowOnSave { get; set; }
    public Exception? ThrowOnUpdate { get; set; }
    public Exception? ThrowOnRemove { get; set; }

    private readonly Dictionary<string, Club> _store = new();

    public Task<Optional<Club>> ById(ClubId clubId)
    {
        if (ThrowOnFindById is not null) throw ThrowOnFindById;

        if (_store.TryGetValue(clubId.Value, out var club))
            return Task.FromResult(Optional.Of(club));

        return Task.FromResult<Optional<Club>>(Optional.Empty);
    }

    public Task Save(Club entity)
    {
        if (ThrowOnSave is not null) throw ThrowOnSave;

        _store[entity.Id.Value] = entity;
        if (!SavedClubs.Contains(entity))
            SavedClubs.Add(entity);

        return Task.CompletedTask;
    }

    public Task Remove(Club entity)
    {
        if (ThrowOnRemove is not null) throw ThrowOnRemove;

        _store.Remove(entity.Id.Value);
        if (!RemovedClubs.Contains(entity))
            RemovedClubs.Add(entity);

        // optional: also remove from Saved/Updated lists to mimic “no longer present”
        SavedClubs.Remove(entity);
        UpdatedClubs.Remove(entity);

        return Task.CompletedTask;
    }

    // Helper for tests (kept because it’s convenient)
    public Task Seed(Club club)
    {
        _store[club.Id.Value] = club;
        return Task.CompletedTask;
    }

    public Task Update(Club entity)
    {
        if (ThrowOnUpdate is not null) throw ThrowOnUpdate;

        _store[entity.Id.Value] = entity;
        if (!UpdatedClubs.Contains(entity))
            UpdatedClubs.Add(entity);

        return Task.CompletedTask;
    }
}
