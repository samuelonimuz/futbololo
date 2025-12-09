using Domaincrafter.Domaincrafter;

namespace Hattrick.Domain.World;

public sealed class SeasonId(string? id = "") : UuidEntityId(id)
{
    public static SeasonId create() => new SeasonId(Guid.NewGuid().ToString());
}