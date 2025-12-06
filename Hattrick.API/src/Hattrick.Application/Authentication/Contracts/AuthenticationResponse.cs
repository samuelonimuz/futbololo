namespace Hattrick.Application.Authentication.Contracts;

public record AuthenticationResponse(string AccessToken, string RefreshToken);