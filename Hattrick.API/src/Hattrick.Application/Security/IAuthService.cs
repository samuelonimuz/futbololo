using System;
using Hattrick.Application.Authentication.Contracts;
using Hattrick.Domain.Authentication;

namespace Hattrick.Application.Security;

public interface IAuthService
{
    Task<AuthorizationServiceResponse> GenerateAndSaveTokensAsync(User user, CancellationToken ct);
}
