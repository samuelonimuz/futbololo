namespace Hattrick.Domain.Matches.MatchEvents;

public class EndMatchEvent : MatchEvent
{
    public int BallPossessionHome { get; set; }
    public int BallPossessionAway { get; set; }

    public int HomeScore { get; set; }
    public int AwayScore { get; set; }
    
    private EndMatchEvent(MatchId matchId, int minute, int homeScore, int awayScore, int ballPossessionHome, int ballPossessionAway) : base(matchId, minute, EventType.EndMatch)
    {
        BallPossessionHome = ballPossessionHome;
        BallPossessionAway = ballPossessionAway;
        HomeScore = homeScore;
        AwayScore = awayScore;
    }

    public static EndMatchEvent Create(MatchId matchId, int minute, int homeScore, int awayScore,  int ballPossessionHome, int ballPossessionAway)
    {
        return new EndMatchEvent(
            matchId,
            minute,
            homeScore,
            awayScore,
            ballPossessionHome,
            ballPossessionAway
            );
    }
}