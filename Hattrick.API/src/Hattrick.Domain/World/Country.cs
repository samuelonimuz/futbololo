using Domaincrafter.Domaincrafter;

namespace Hattrick.Domain.World;

public sealed class CountryId(string? id = "") : UuidEntityId(id)
{
    public static CountryId create() => new CountryId(Guid.NewGuid().ToString());
}