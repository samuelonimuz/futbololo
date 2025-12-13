namespace Hattrick.Domain.Matches.MatchEvents;

public class StartMatchEvent : MatchEvent
{
    public string TeamLeft { get; set; }
    public string TeamRight { get; set; }
    
    private StartMatchEvent(MatchEventId id, MatchId matchId, int minute, string teamLeft, string teamRight) : base(id, matchId, minute, EventType.StartMatch)
    {
        TeamLeft = teamLeft;
        TeamRight = teamRight;
    }

    public static StartMatchEvent Create(MatchId matchId, int minute, string teamLeft, string teamRight)
    {
        return new StartMatchEvent(
            MatchEventId.Create(),
            matchId,
            minute,
            teamLeft,
            teamRight
        );
    }

    public override void ValidateState()
    {
        throw new NotImplementedException();
    }
}