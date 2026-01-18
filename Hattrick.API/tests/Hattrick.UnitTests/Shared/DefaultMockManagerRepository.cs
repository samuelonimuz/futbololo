using Aornis;
using Hattrick.Domain.Authentication;
using Hattrick.Domain.Authentication.Managers;
using Hattrick.Domain.Authentication.Users;

namespace Hattrick.UnitTests.Shared;

public class DefaultMockManagerRepository : IManagerRepository
{
    public List<Manager> SavedManagers { get; } = new();

    public Exception? ThrowOnSave { get; set; }
    public Exception? ThrowOnFindById { get; set; }
    public Exception? ThrowOnGetByUserId { get; set; }

    private readonly Dictionary<string, Manager> _store = new();

    public Task<Optional<Manager>> ById(ManagerId managerId)
    {
        if (ThrowOnFindById is not null) throw ThrowOnFindById;

        if (_store.TryGetValue(managerId.ToString(), out var manager))
            return Task.FromResult(Optional.Of(manager));

        return Task.FromResult<Optional<Manager>>(Optional.Empty);
    }

    public Task Save(Manager manager)
    {
        if (ThrowOnSave is not null) throw ThrowOnSave;

        _store[manager.Id.ToString()] = manager;
        if (!SavedManagers.Contains(manager))
            SavedManagers.Add(manager);

        return Task.CompletedTask;
    }

    public Task Remove(Manager manager)
    {
        _store.Remove(manager.Id.ToString());
        SavedManagers.Remove(manager);
        return Task.CompletedTask;
    }

    public Task<Optional<Manager>> GetByUserIdAsync(UserId userId)
    {
        if (ThrowOnGetByUserId is not null) throw ThrowOnGetByUserId;

        var manager = _store.Values.FirstOrDefault(m => m.UserId == userId);
        return Task.FromResult(manager is null ? Optional.Empty : Optional.Of(manager));
    }
}