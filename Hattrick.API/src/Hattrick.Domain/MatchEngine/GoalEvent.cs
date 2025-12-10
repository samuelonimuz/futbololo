namespace Hattrick.Domain.MatchEngine;

public class GoalEvent : MatchEvent
{
    public GoalEvent()
    {
        EventType = "Goal";
    }
        
    public string ScoringTeam { get; set; }
    public string Scorer { get; set; }
}