using Domaincrafters.Application;
using Hattrick.Application.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Hattrick.Infrastructure.WebApi.Controllers;

public sealed record RegisterNewUserBody
{
    [Required] public required string Username { get; init; }
    [Required] public required string Email { get; init; }
    [Required] public required string Password { get; init; }
}

public class RegisterNewUserController
{
    public static async Task<Results<Created, ProblemHttpResult>> Invoke(
        [FromBody] RegisterNewUserBody body,
        [FromServices] IUseCase<RegisterNewUserRequest, Task<string>> registerNewUser
    )
    {
        var input = new RegisterNewUserRequest(body.Username, body.Email, body.Password);

        string userId = await registerNewUser.Execute(input);

        return TypedResults.Created($"/users/{userId}");
    }
}