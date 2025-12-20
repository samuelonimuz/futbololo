namespace Hattrick.Infrastructure.WebApi.Controllers.Responses;

public record CountryResponse(
    string Name,
    string IsoCode,
    string FlagUrl);