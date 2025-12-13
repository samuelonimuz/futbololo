namespace Hattrick.Domain.Matches.MatchEvents;

public class GoalEvent : MatchEvent
{
    public string ScoringTeam { get; private set; }
    public string Scorer { get; private set; }

    // Private constructor met parameters
    private GoalEvent(
        MatchEventId id, 
        MatchId matchId, 
        int minute,
        string scorer,
        string scoringTeam
        ) : base(id, matchId, minute, EventType.Goal)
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
            MatchEventId.Create(),
            matchId,
            minute,
            scorer ?? throw new ArgumentNullException(nameof(scorer)),
            scoringTeam ?? throw new ArgumentNullException(nameof(scoringTeam)));
    }

    public sealed override void ValidateState()
    {
        if (Minute is < 0 or > 120)
            throw new InvalidOperationException("Minute must be between 0 and 120");
        
        if (string.IsNullOrWhiteSpace(ScoringTeam))
            throw new InvalidOperationException("ScoringTeam is required");
            
        if (string.IsNullOrWhiteSpace(Scorer))
            throw new InvalidOperationException("Scorer is required");
    }
}