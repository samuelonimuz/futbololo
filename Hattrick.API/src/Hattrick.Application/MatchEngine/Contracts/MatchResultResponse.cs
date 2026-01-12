using Hattrick.Domain.Matches.MatchEvents;

namespace Hattrick.Application.MatchEngine.Contracts;

// DTO voor API response
public record MatchEventDto(
    string EventType,
    int Minute,
    string MatchId,
    Dictionary<string, object> Data // Extra data per event type
);

public class MatchResultResponse
{
    public List<MatchEventDto> Events { get; init; } = new();
    public int RoundNumber { get; set; }

    public MatchResultResponse()
    {
    }

    public MatchResultResponse(List<MatchEvent> events)
    {
        Events = events.Select(ToDto).ToList();
    }
    
    private MatchEventDto ToDto(MatchEvent matchEvent)
    {
        var data = new Dictionary<string, object>();
        
        switch (matchEvent)
        {
            case GoalEvent goal:
                data["scorer"] = goal.Scorer;
                data["scoringTeam"] = goal.ScoringTeam;
                break;
                
            case StartMatchEvent start:
                data["homeTeam"] = start.TeamHome;
                data["awayTeam"] = start.TeamAway;
                break;
            case YellowCardEvent yellow:
                data["player"] =  yellow.Player;
                data["Team"] = yellow.Team;
                break;
            case EndMatchEvent end:
                data["homeScore"] = end.HomeScore;
                data["awayScore"] = end.AwayScore;
                data["ballPossessionHome"] = end.BallPossessionHome;
                data["ballPossessionAway"] = end.BallPossessionAway;
                break;
                
            // Voeg andere event types toe
        }
        
        return new MatchEventDto(
            matchEvent.EventType.ToDisplayName(),
            matchEvent.Minute,
            matchEvent.MatchId.Value,
            data
        );
    }
}