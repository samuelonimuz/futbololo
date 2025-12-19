namespace Hattrick.Infrastructure.WebApi.Controllers.Responses;

public class TableEntryResponse
{
    //public string LeagueId { get; set;}
    // public string ClubId { get; set; }
    public string ClubName { get; set; }
    public int Position { get; set; }
    public int Won { get; set; }
    public int Drawn { get; set; }
    public int Lost { get; set; }
    public int GoalsFor { get; set; }
    public int GoalsAgainst { get; set; }
    public int Points { get; set; }
    public int PlayedGames { get; set; }
    public int GoalDifference { get; set; }
}