namespace Hattrick.Infrastructure.WebApi.Controllers.Responses;

public sealed record TransferClubInfoResponse(
    string ClubId,
    string ClubName,
    string ShieldUrl
);