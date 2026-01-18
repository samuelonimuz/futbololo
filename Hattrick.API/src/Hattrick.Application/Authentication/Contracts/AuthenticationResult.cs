using Hattrick.Domain.Authentication;
using Hattrick.Domain.Authentication.Users;

namespace Hattrick.Application.Authentication.ResultDTOs;

public record AuthenticationResult(UserId UserId, string AccessToken, string RefreshToken);