using Domaincrafters.Domain;

namespace Hattrick.Domain.Matches;

public sealed class MatchId(string? id = "") : UuidEntityId(id)
{
    public static MatchId Create() => new MatchId(Guid.NewGuid().ToString());
}

public class Match : Entity<MatchId>
{
    private Match(MatchId id) : base(id)
    {
    }

    public static Match Create()
    {
        return new Match(MatchId.Create());
    }

    public override void ValidateState()
    {
        throw new NotImplementedException();
    }
}