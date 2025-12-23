using Hattrick.Application.Contracts.Data;

namespace Hattrick.Application.SquadDashboard.Contracts;

public record RenewPlayerContractResult(
    PlayerData Player,
    decimal NewWageBudget
    );