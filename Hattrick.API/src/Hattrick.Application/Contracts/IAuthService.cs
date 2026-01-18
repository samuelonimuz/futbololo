using System;
using Hattrick.Application.Authentication.ResultDTOs;
using Hattrick.Domain.Authentication;
using Hattrick.Domain.Authentication.Users;

namespace Hattrick.Application.Contracts;

public interface IAuthService
{
    Task<AuthorizationServiceResult> GenerateAndSaveTokensAsync(User user, CancellationToken ct);
}
