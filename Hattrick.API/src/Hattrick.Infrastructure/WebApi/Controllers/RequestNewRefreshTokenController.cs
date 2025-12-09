using Hattrick.Application.Authentication;
using Hattrick.Application.Authentication.ResultDTOs;
using Hattrick.Application.Shared;
using Hattrick.Infrastructure.WebApi.Controllers.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Hattrick.Infrastructure.WebApi.Controllers;

public class RequestNewRefreshTokenController
{
    public static async Task<Results<Ok<RefreshTokenResponse>, UnauthorizedHttpResult>> Invoke(
        [FromServices] IUseCaseCustom<RefreshTokenRequest, Task<AuthenticationResult>> requestNewRefreshToken,
        HttpContext context,
        CancellationToken ct
    )
    {
        var incomingRefreshToken = context.Request.Cookies["refreshToken"];

        if (string.IsNullOrEmpty(incomingRefreshToken))
        {
            return TypedResults.Unauthorized();
        }

        try
        {
            var authResult = await requestNewRefreshToken.Execute(new RefreshTokenRequest(incomingRefreshToken), ct);

            context.Response.Cookies.Append("refreshToken", authResult.RefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = false, //set to true later in production
                SameSite = SameSiteMode.Strict,
                Expires = DateTime.UtcNow.AddDays(7)
            });

            return TypedResults.Ok(new RefreshTokenResponse(
                authResult.UserId.ToString(),
                authResult.AccessToken
            ));
        }
        catch (Exception)
        {
            context.Response.Cookies.Delete("refreshToken");
            return TypedResults.Unauthorized();
        }
    }
}