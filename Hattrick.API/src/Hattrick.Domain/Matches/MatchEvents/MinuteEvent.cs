namespace Hattrick.Domain.Matches.MatchEvents;

public class MinuteEvent : MatchEvent
{
    private MinuteEvent(
        MatchEventId id, 
        MatchId matchId, 
        int minute) : base(id, matchId, minute, EventType.Minute)
    {
        // ValidateState(); TODO: add later maybe
    }

    public static MinuteEvent Create(
        MatchId matchId,
        int minute)
    {
        return new MinuteEvent(
            MatchEventId.Create(),
            matchId,
            minute);
    }

    public sealed override void ValidateState()
    {
        throw new NotImplementedException();
    }
}