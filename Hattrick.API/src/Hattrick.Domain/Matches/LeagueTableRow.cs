using Domaincrafters.Domain;

namespace Hattrick.Domain.Matches;

public sealed class LeagueTableRowId(string? id = "") : UuidEntityId(id)
{
    public static LeagueTableRowId create() => new LeagueTableRowId(Guid.NewGuid().ToString());
}