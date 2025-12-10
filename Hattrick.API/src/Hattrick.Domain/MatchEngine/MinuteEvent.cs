namespace Hattrick.Domain.MatchEngine;

public class MinuteEvent : MatchEvent
{
    public MinuteEvent()
    {
        EventType = "Minute";
    }
}