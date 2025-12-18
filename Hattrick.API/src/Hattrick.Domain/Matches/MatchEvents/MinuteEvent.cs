namespace Hattrick.Domain.Matches.MatchEvents;

public class MinuteEvent : MatchEvent
{
    private MinuteEvent(
        MatchId matchId, 
        int minute) : base(matchId, minute, EventType.Minute)
    {
        // ValidateState(); TODO: add later maybe
    }

    public static MinuteEvent Create(
        MatchId matchId,
        int minute)
    {
        return new MinuteEvent(
            matchId,
            minute);
    }

    public void ValidateState()
    {
        throw new NotImplementedException();
    }
}