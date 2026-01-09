using Domaincrafters.Application;
using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Application.SquadDashboard;
using Hattrick.Domain.Players;
using Hattrick.Infrastructure.WebApi.Controllers.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using TransferSortField = Hattrick.Application.Contracts.Ports.TransferSortField;

namespace Hattrick.Infrastructure.WebApi.Controllers;

public static class GetTransferListController
{
    public static async Task<IResult> Invoke(
        [FromServices] IGetTransferListQuery query,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] PlayerPosition? position = null,
        [FromQuery] TransferSortField sortBy = TransferSortField.MarketValue,
        [FromQuery] Sorting direction = Sorting.Desc,
        CancellationToken ct = default
    )
    {
        var (items, total) = await query.Fetch(page, pageSize, position, sortBy, direction , ct);

        var responseItems = items.Select(p => new TransferPlayerResponse(
            Id: p.Id,
            FullName: p.FullName,
            FaceUrl: p.FaceUrl,
            NaturalPosition: p.NaturalPosition.ToString(),
            Age: CalculateAge(p.DateOfBirth),
            OverallRating: p.OverallRating,
            CurrentClubId: p.CurrentClubId,
            CurrentClubName: p.CurrentClubName,
            MarketValueAmount: p.MarketValueAmount,
            MarketValueCurrency: p.MarketValueCurrency
        )).ToList();

        return Results.Ok(new
        {
            Page = page,
            PageSize = pageSize,
            TotalItems = total,
            SortBy = sortBy.ToString(),
            Direction = direction.ToString(),
            Items = responseItems
        });
    }

    private static int CalculateAge(DateOnly dob)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var age = today.Year - dob.Year;
        if (dob > today.AddYears(-age)) age--;
        return age;
    }
}