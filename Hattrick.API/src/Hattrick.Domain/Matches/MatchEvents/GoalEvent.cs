namespace Hattrick.Domain.Matches.MatchEvents;

public class GoalEvent : MatchEvent
{
    public string ScoringTeam { get; private set; }
    public string Scorer { get; private set; }

    private GoalEvent(
        MatchId matchId, 
        int minute,
        string scorer,
        string scoringTeam
        ) : base(matchId, minute, EventType.Goal)
    {
        ScoringTeam = scoringTeam;
        Scorer = scorer;
        ValidateState();
    }

    public static GoalEvent Create(
        MatchId matchId, 
        int minute, 
        string scorer,
        string scoringTeam)
    {
        return new GoalEvent(
            matchId,
            minute,
            scorer ?? throw new ArgumentNullException(nameof(scorer)),
            scoringTeam ?? throw new ArgumentNullException(nameof(scoringTeam)));
    }

    public void ValidateState()
    {
        if (Minute is < 0 or > 120)
            throw new InvalidOperationException("Minute must be between 0 and 120");
        
        if (string.IsNullOrWhiteSpace(ScoringTeam))
            throw new InvalidOperationException("ScoringTeam is required");
            
        if (string.IsNullOrWhiteSpace(Scorer))
            throw new InvalidOperationException("Scorer is required");
    }
}