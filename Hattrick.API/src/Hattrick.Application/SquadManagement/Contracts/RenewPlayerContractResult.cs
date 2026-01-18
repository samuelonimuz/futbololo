using System.Diagnostics.CodeAnalysis;
using Hattrick.Application.Contracts.Data;

namespace Hattrick.Application.SquadDashboard.Contracts;

[ExcludeFromCodeCoverage]
public record RenewPlayerContractResult(
    PlayerData Player,
    decimal NewWageBudget
    );