namespace Hattrick.Domain.Matches.MatchEvents;

public class MinuteEvent : MatchEvent
{
    private MinuteEvent(
        MatchId matchId, 
        int minute) : base(matchId, minute, EventType.Minute)
    {
        
    }

    public static MinuteEvent Create(
        MatchId matchId,
        int minute)
    {
        return new MinuteEvent(
            matchId,
            minute);
    }
}