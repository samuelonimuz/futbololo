namespace Hattrick.Infrastructure.WebApi.Controllers.Responses;

public sealed record TransferDealResponse(
    TransferPlayerResponse Player,
    TransferClubInfoResponse FromClub,
    TransferClubInfoResponse ToClub,
    int ContractSeasons

);

