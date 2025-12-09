using Domaincrafter.Domaincrafter;

namespace Hattrick.Domain.World;

public sealed class LeagueId(string? id = "") : UuidEntityId(id)
{
    public static LeagueId create() => new LeagueId(Guid.NewGuid().ToString());
}