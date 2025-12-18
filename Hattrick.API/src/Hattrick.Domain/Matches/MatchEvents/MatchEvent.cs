using Domaincrafters.Domain;

namespace Hattrick.Domain.Matches.MatchEvents;

public abstract class MatchEvent
{
    public MatchId MatchId { get; protected set; }
    public int Minute { get; protected set; }
    public EventType EventType { get; protected set; }
    
    // Protected constructor voor Entity Framework en inheritance
    protected MatchEvent(MatchId matchId, int minute, EventType eventType)
    {
        MatchId = matchId;
        Minute = minute;
        EventType = eventType;
    }
}

// Add events here when there are new ones and in client
public enum EventType
{
    Goal,
    Minute,
    StartMatch,
    YellowCard,
    EndMatch
}

public static class EventTypeExtentions
{
    public static string ToDisplayName(this EventType eventType)
    {
        return eventType switch
        {
            EventType.Goal => "Goal",
            EventType.Minute => "Minute",
            EventType.StartMatch => "StartMatch",
            EventType.YellowCard => "YellowCard",
            EventType.EndMatch => "EndMatch",
            _ => "Unknown"
        };
    }
}