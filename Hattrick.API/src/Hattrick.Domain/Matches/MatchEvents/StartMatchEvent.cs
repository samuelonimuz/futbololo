namespace Hattrick.Domain.Matches.MatchEvents;

public class StartMatchEvent : MatchEvent
{
    public string TeamHome { get; set; }
    public string TeamAway { get; set; }
    
    private StartMatchEvent(MatchId matchId, int minute, string teamHome, string teamAway) : base(matchId, minute, EventType.StartMatch)
    {
        TeamHome = teamHome;
        TeamAway = teamAway;
    }

    public static StartMatchEvent Create(MatchId matchId, int minute, string teamHome, string teamAway)
    {
        return new StartMatchEvent(
            matchId,
            minute,
            teamHome,
            teamAway
        );
    }
}