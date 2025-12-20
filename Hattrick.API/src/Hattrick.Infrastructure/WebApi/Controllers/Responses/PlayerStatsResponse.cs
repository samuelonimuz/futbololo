namespace Hattrick.Infrastructure.WebApi.Controllers.Responses;

public record PlayerStatsResponse(
    int Attacking,
    int Defending,
    int Passing,
    int Dribbling,
    int Pace,
    int Stamina,
    int Goalkeeping,
    int Mental);