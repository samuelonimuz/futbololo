namespace Hattrick.Application.Authentication.ResultDTOs;

public record AuthorizationServiceResult(string UserId, string AccessToken, string RefreshToken);