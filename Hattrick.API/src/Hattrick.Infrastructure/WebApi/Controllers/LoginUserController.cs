using System;
using Hattrick.Application.Authentication;
using Hattrick.Application.Authentication.Contracts;
using Hattrick.Infrastructure.WebApi.Controllers.Responses;
using Hattrick.Application.Shared;
using Domaincrafters.Application;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using static Microsoft.AspNetCore.Http.Results;
using Microsoft.AspNetCore.Mvc;

namespace Hattrick.Infrastructure.WebApi.Controllers;

public sealed record LoginUserBody
{
	public required string Email { get; init; }
	public required string Password { get; init; }
}


public class LoginUserController
{
    public static async Task<Ok<LoginResponse>> Invoke(
        [FromBody] LoginUserBody body,
        [FromServices] IUseCaseCustom<LoginUserRequest, Task<AuthenticationResponse>> loginUseCase,
        HttpContext context,
        CancellationToken ct
        )
	{
        var input = new LoginUserRequest(body.Email, body.Password);

        var authResult = await loginUseCase.Execute(input);

        context.Response.Cookies.Append("refreshToken", authResult.RefreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = false, //set to true later in production
            SameSite = SameSiteMode.Strict,
            Expires = DateTime.UtcNow.AddDays(7)
        });

        var responseBody = new LoginResponse(authResult.UserId.ToString(), authResult.AccessToken);
        
        return TypedResults.Ok(responseBody);
    }		
}
