using Domaincrafters.Domain;

namespace Hattrick.Domain.Matches.MatchEvents;

public sealed class MatchEventId(string? id = "") : UuidEntityId(id)
{
    public static MatchEventId Create() => new MatchEventId(Guid.NewGuid().ToString());
}

public abstract class MatchEvent : Entity<MatchEventId>
{
    public MatchId MatchId { get; protected set; }
    public int Minute { get; protected set; }
    public EventType EventType { get; protected set; }
    
    // Protected constructor voor Entity Framework en inheritance
    protected MatchEvent(MatchEventId id, MatchId matchId, int minute, EventType eventType) 
        : base(id)
    {
        MatchId = matchId;
        Minute = minute;
        EventType = eventType;
    }

    public abstract override void ValidateState();
}

// Add events here when there are new ones and in client
public enum EventType
{
    Goal,
    Minute,
    StartMatch
}

public static class EventTypeExtentions
{
    public static string ToDisplayName(this EventType eventType)
    {
        return eventType switch
        {
            EventType.Goal => "Goal",
            EventType.Minute => "Minute",
            _ => "Unknown"
        };
    }
}