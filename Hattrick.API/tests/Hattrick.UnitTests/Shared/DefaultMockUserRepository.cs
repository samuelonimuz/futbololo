using Aornis;
using Hattrick.Domain.Authentication;
using Hattrick.Domain.Authentication.Users;
using Hattrick.Domain.Matches;

namespace Hattrick.UnitTests.Shared;

public class DefaultMockUserRepository : IUserRepository
{
    
    public List<User> SavedUsers { get; } = new();
    public Exception? ThrowOnSave { get; set; }
    public Exception? ThrowOnFindById { get; set; }

    private readonly Dictionary<string, User> _userStore = new();

    public Task<Optional<User>> ById(UserId userId)
    {
        if (ThrowOnFindById is not null)
            throw ThrowOnFindById;

        var user = _userStore.Values.FirstOrDefault(u => u.Id == userId);

        return Task.FromResult(
            user != null ? Optional.Of(user) : Optional.Empty
        );
    }

    public async Task Save(User user)
    {
        if (ThrowOnSave is not null)
            throw ThrowOnSave;

        await Task.Delay(1); // simulate latency
        _userStore[user.Id.ToString()] = user;
        SavedUsers.Add(user);
    }

    public Task Remove(User user)
    {
        _userStore.Remove(user.Id.ToString());
        return Task.CompletedTask;
    }

    public Task<Optional<User>> ByEmail(Email email)
    {
        if (ThrowOnFindById is not null)
            throw ThrowOnFindById;

        var user = _userStore.Values.FirstOrDefault(u => u.Email.Equals(email));

        return Task.FromResult(
            user != null ? Optional.Of(user) : Optional.Empty
        );
    }

}