using Domaincrafters.Application;
using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Application.SquadDashboard;
using Hattrick.Infrastructure.WebApi.Controllers.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Hattrick.Infrastructure.WebApi.Controllers;

public static class GetTransferListController
{
    public static async Task<Results<Ok<IReadOnlyList<TransferPlayerResponse>>, BadRequest>> Invoke(
        [FromServices] IUseCase<GetTransferListInput, Task<IReadOnlyList<PlayerData>>> useCase,
        CancellationToken ct
    )
    {
        var players = await useCase.Execute(new GetTransferListInput());

        var response = players.Select(p => new TransferPlayerResponse(
            Id: p.Id,
            FullName: p.FullName,
            FaceUrl: p.FaceUrl,
            Position: p.NaturalPosition.ToString(),
            Age: p.Age,
            OverallRating: p.OverallRating,
            CurrentClubId: p.CurrentClubId,
            MarketValueAmount: p.MarketValueAmount,
            MarketValueCurrency: p.MarketValueCurrency
        )).ToList();

        return TypedResults.Ok((IReadOnlyList<TransferPlayerResponse>)response);
    }
}