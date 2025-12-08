using Hattrick.Domain.Authentication;

namespace Hattrick.Application.Authentication.Contracts;

public record AuthenticationResponse(UserId UserId, string AccessToken, string RefreshToken);