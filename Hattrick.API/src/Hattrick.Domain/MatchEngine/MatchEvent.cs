namespace Hattrick.Domain.MatchEngine;

public class MatchEvent
{
    public string? MatchId { get; set; } // string for prototype purposes
    public int Minute { get; set; }
    public string? EventType { get; protected set; }
}