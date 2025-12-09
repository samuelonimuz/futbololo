using Domaincrafter.Domaincrafter;

namespace Hattrick.Domain.Match;

public sealed class MatchEventId(string? id = "") : UuidEntityId(id)
{
    public static MatchEventId create() => new MatchEventId(Guid.NewGuid().ToString());
}