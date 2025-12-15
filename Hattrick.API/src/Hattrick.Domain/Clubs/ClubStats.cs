namespace Hattrick.Domain.Clubs;

public class ClubStats
{
    public int Points { get; private set; }
    public int Wins { get; set; }
    public int Draws { get; set; }
    public int Losses { get; set; }
    public int Goals { get; set; }
    public int MatchesPlayed => Wins + Draws + Losses;
}