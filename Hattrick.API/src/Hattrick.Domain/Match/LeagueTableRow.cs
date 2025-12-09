using Domaincrafter.Domaincrafter;

namespace Hattrick.Domain.Match;

public sealed class LeagueTableRowId(string? id = "") : UuidEntityId(id)
{
    public static LeagueTableRowId create() => new LeagueTableRowId(Guid.NewGuid().ToString());
}