using Hattrick.Domain.Authentication;

namespace Hattrick.Application.Authentication.Contracts;

public record AuthenticationResult(UserId UserId, string AccessToken, string RefreshToken);