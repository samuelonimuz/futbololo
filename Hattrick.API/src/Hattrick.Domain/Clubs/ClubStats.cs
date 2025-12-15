namespace Hattrick.Domain.Clubs;

public class ClubStats
{
    public int Points { get; private set; } = 0;
    public int Wins { get; set; } = 0;
    public int Draws { get; set; } = 0;
    public int Losses { get; set; } = 0;
    public int Goals { get; set; } = 0;
    public int MatchesPlayed => Wins + Draws + Losses;
}