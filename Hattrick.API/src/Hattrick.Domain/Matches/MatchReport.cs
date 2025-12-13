using Domaincrafters.Domain;

namespace Hattrick.Domain.Matches;

public sealed class MatchReportId(string? id = "") : UuidEntityId(id)
{
    public static MatchReportId Create() => new MatchReportId(Guid.NewGuid().ToString());
}