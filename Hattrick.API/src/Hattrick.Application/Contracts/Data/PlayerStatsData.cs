namespace Hattrick.Application.Contracts.Data;

public class PlayerStatsData
{
    public required string Id { get; init; }
    public required string PlayerId { get; init; }
    public required int Attacking { get; init; }
    public required int Defending { get; init; }
    public required int Passing { get; init; }
    public required int Dribbling { get; init; }
    public required int Pace { get; init; }
    public required int Stamina { get; init; }
    public required int Goalkeeping { get; init; }
    public required int Mental { get; init; }
    
    public int TotalStats => Attacking + Defending + Passing + Dribbling + 
                             Pace + Stamina + Goalkeeping + Mental;
    
    public int AverageStats => TotalStats / 8;
}