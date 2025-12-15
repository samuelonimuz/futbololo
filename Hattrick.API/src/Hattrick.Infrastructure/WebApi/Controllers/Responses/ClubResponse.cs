using Hattrick.Domain.Players;

namespace Hattrick.Infrastructure.WebApi.Controllers.Responses;

public record ClubResponse(
    string Id,
    string Name,
    string ShieldUrl,
    string CountryCode,
    string League,
    string Tier
);