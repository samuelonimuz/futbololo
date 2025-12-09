using Domaincrafter.Domaincrafter;

namespace Hattrick.Domain.Match;

public sealed class MatchId(string? id = "") : UuidEntityId(id)
{
    public static MatchId create() => new MatchId(Guid.NewGuid().ToString());
}