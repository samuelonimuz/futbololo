namespace Hattrick.Domain.Matches.MatchEvents;

public class YellowCardEvent : MatchEvent
{
    public string Player { get; set; }
    public string Team { get; set; }
    
    private YellowCardEvent(MatchId matchId, int minute, string player, string team) : base(matchId, minute, MatchEvents.EventType.YellowCard)
    {
        Player = player;
        Team = team;
    }

    public static YellowCardEvent Create(MatchId matchId, int minute, string player, string team)
    {
        return new YellowCardEvent(matchId, minute, player, team);
    }
}