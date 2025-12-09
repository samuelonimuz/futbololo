namespace Hattrick.Infrastructure.WebApi.Controllers.Responses;

public record RefreshTokenResponse(string UserId, string AccessToken);