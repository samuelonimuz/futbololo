using Domaincrafters.Domain;
using Hattrick.Domain.Club;
using Hattrick.Domain.Players;
using Hattrick.Domain.World;

namespace Hattrick.Domain.Match;

public sealed class MatchId(string? id = "") : UuidEntityId(id)
{
    public static MatchId create() => new MatchId(Guid.NewGuid().ToString());
}