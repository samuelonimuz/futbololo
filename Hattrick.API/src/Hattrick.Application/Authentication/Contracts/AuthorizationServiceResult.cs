namespace Hattrick.Application.Authentication.Contracts;

public record AuthorizationServiceResult(string UserId, string AccessToken, string RefreshToken);