using Domaincrafter.Domaincrafter;

namespace Hattrick.Domain.World;

public sealed class LeagueMembershipId(string? id = "") : UuidEntityId(id)
{
    public static LeagueMembershipId create() => new LeagueMembershipId(Guid.NewGuid().ToString());
}