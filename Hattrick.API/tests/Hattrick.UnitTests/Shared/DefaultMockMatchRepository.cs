using Aornis;
using Hattrick.Domain.Matches;

namespace Hattrick.UnitTests.Shared;

public class DefaultMockMatchRepository : IMatchRepository
{
    public List<Match> SavedMatches { get; } = new();
    public Exception? ThrowOnSave { get; set; }
    public Exception? ThrowOnFindById { get; set; }

    public readonly Dictionary<string, Match> _matchStore = new();

    public Task<Optional<Match>> ById(MatchId matchId)
    {
        if (ThrowOnFindById is not null)
            throw ThrowOnFindById;

        var match = _matchStore.Values.FirstOrDefault(m => m.Id == matchId);

        return Task.FromResult(
            match != null ? Optional.Of(match) : Optional.Empty
        );
    }

    public async Task Save(Match match)
    {
        if (ThrowOnSave is not null)
            throw ThrowOnSave;

        await Task.Delay(1); // simulate latency
        _matchStore[match.Id.ToString()] = match;
        SavedMatches.Add(match);
    }

    public Task Delete(Match match)
    {
        _matchStore.Remove(match.Id.ToString());
        return Task.CompletedTask;
    }

    // If your IRepository requires Remove, keep it like your reference:
    public Task Remove(Match entity)
    {
        throw new NotImplementedException();
    }

    public Task<Optional<List<Match>>> AllMatchesByRoundNumber(int roundNumber, MatchId excludeId)
    {
        var matches = _matchStore.Values
            .Where(m => m.RoundNumber == roundNumber && m.Id != excludeId)
            .ToList();
        
        // Return an Optional containing the list even if it's empty so callers can
        // distinguish "no other matches" from an absence of data.
        return Task.FromResult(Optional.Of(matches));
    }
}