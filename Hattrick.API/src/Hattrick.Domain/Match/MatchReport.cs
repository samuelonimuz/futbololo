using Domaincrafter.Domaincrafter;

namespace Hattrick.Domain.Match;

public sealed class MatchReportId(string? id = "") : UuidEntityId(id)
{
    public static MatchReportId create() => new MatchReportId(Guid.NewGuid().ToString());
}