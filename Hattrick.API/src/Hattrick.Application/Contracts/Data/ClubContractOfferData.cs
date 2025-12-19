namespace Hattrick.Application.Contracts.Data;

public sealed record ClubContractOfferData(
    string ClubId,
    string ClubName,
    string ShieldUrl,
    string StadiumName,
    int PlayerCount,
    string Tier,

    decimal InitialTransferBudget,
    string SeasonGoal 
);