using Domaincrafters.Application;
using Hattrick.Application.Managers;
using Hattrick.Application.World;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Hattrick.Infrastructure.WebApi.Controllers;

public class SignContractProposalController
{
    public static async Task<Results<Ok, NoContent, NotFound, BadRequest>> Invoke(
        [FromRoute] string managerId,
        [FromRoute] string clubId,
        [FromServices] IUseCase<SignContractProposalInput, Task> signContractUseCase,
        CancellationToken ct
    )
    {
        if (string.IsNullOrWhiteSpace(managerId) || string.IsNullOrWhiteSpace(clubId))
            return TypedResults.BadRequest();

        try
        {
            await signContractUseCase.Execute(new SignContractProposalInput(managerId, clubId));
            return TypedResults.NoContent();
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("not found", StringComparison.OrdinalIgnoreCase))
        {
            return TypedResults.NotFound();
        }
        catch (ArgumentException)
        {
            return TypedResults.BadRequest();
        }
    }
}