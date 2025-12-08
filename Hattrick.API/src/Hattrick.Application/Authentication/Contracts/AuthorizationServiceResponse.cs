namespace Hattrick.Application.Authentication.Contracts;

public record AuthorizationServiceResponse(string UserId, string AccessToken, string RefreshToken);