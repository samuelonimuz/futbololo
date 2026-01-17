using Domaincrafters.Domain;

namespace Hattrick.Domain.Matches;

//will be used in the future to generate more detailed match reports
public sealed class MatchReportId(string? id = "") : UuidEntityId(id)
{
    public static MatchReportId Create() => new MatchReportId(Guid.NewGuid().ToString());
}