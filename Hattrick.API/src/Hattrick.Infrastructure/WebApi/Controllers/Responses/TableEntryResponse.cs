namespace Hattrick.Infrastructure.WebApi.Controllers.Responses;

public class TableEntryResponse(
    string ClubId,
    int Position,
    int Won,
    int Drawn,
    int Lost,
    int GoalsFor, 
    int GoalsAgainst,
    int Points,
    int PlayedGames,
    int GoalDifference);