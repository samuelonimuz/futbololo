namespace Hattrick.Domain.Matches.MatchEvents;

public class StartMatchEvent : MatchEvent
{
    public string TeamLeft { get; set; }
    public string TeamRight { get; set; }
    
    private StartMatchEvent(MatchId matchId, int minute, string teamLeft, string teamRight) : base(matchId, minute, EventType.StartMatch)
    {
        TeamLeft = teamLeft;
        TeamRight = teamRight;
    }

    public static StartMatchEvent Create(MatchId matchId, int minute, string teamLeft, string teamRight)
    {
        return new StartMatchEvent(
            matchId,
            minute,
            teamLeft,
            teamRight
        );
    }
}