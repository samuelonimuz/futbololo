using System.ComponentModel.DataAnnotations;
using Domaincrafters.Application;
using Hattrick.Application.Authentication;
using Hattrick.Application.Authentication.ResultDTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Hattrick.Infrastructure.WebApi.Controllers;

public sealed record CreateManagerBody
{
    [Required] public required string UserId { get; init; }
    [Required] public required string DisplayName { get; init; }
    [Required] public required string CountryCode { get; init; }
    [Required] public required string CountryName { get; init; }
    public string? ProfilePictureUrl { get; init; }
}

public static class CreateManagerController
{
    public static async Task<Ok<ManagerCreationResult>> Invoke(
        [FromBody] CreateManagerBody body,
        [FromServices] IUseCase<CreateManagerInput, Task<ManagerCreationResult>> createManagerUseCase,
        CancellationToken ct
    )
    {
        var input = new CreateManagerInput(
            body.UserId,
            body.DisplayName,
            body.CountryCode,
            body.CountryName,
            body.ProfilePictureUrl
        );

        var managerId = await createManagerUseCase.Execute(input);
        return TypedResults.Ok(managerId);
    }
}