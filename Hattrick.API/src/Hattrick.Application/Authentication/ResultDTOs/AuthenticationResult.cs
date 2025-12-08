using Hattrick.Domain.Authentication;

namespace Hattrick.Application.Authentication.ResultDTOs;

public record AuthenticationResult(UserId UserId, string AccessToken, string RefreshToken);