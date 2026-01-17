using Hattrick.Application.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using Hattrick.Application.Authentication.ResultDTOs;
using Hattrick.Application.Shared;
using Hattrick.Domain.Authentication;
using Hattrick.Domain.Authentication.Users;
using Hattrick.Infrastructure.WebApi.Controllers.Responses;

namespace Hattrick.Infrastructure.WebApi.Controllers;

public sealed record RegisterNewUserBody
{
    [Required] public required string Username { get; init; }
    [Required] public required string Email { get; init; }
    [Required] public required string Password { get; init; }
}

public class RegisterNewUserController
{
    public static async Task<Created<RegisterResponse>> Invoke(
        [FromBody] RegisterNewUserBody body,
        [FromServices] IUseCaseCustom<RegisterNewUserInput, Task<AuthenticationResult>> registerNewUser,
        HttpContext context,
        CancellationToken ct
    )
    {
        var input = new RegisterNewUserInput(body.Username, new Email(body.Email), body.Password);
        
        var authResult = await registerNewUser.Execute(input);

        context.Response.Cookies.Append("refreshToken", authResult.RefreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = false, //set to true later in production
            SameSite = SameSiteMode.Strict,
            Expires = DateTime.UtcNow.AddDays(7)
        });
        
        var responseBody = new RegisterResponse(authResult.AccessToken);

        return TypedResults.Created($"/users/{authResult.UserId}", responseBody);
    }
}