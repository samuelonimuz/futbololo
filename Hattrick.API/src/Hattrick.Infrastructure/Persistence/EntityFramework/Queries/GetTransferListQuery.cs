using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Hattrick.Infrastructure.WebApi.Controllers.Responses;
using Microsoft.EntityFrameworkCore;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Queries;

public sealed class GetTransferListQuery(
    QueryContextBase ctx
) : IGetTransferListQuery
{
    public async Task<IReadOnlyList<PlayerData>> Fetch( CancellationToken ct = default)
    {
        return await ctx.Players
            .AsNoTracking()
            .Where(p => p.IsOnTransferList == true)
            .Select(p => new PlayerData
            {
                Id = p.Id,
                FullName = p.FullName,
                FaceUrl = p.FaceUrl,
                NaturalPosition = p.NaturalPosition,
                OverallRating = p.OverallRating,
                CurrentClubId = p.CurrentClubId,
                DateOfBirth = p.DateOfBirth,


                TrainingLevel = p.TrainingLevel,
                Nationality = p.Nationality,
                HeightCm = p.HeightCm,
                WeightKg = p.WeightKg,
                PreferredFoot = p.PreferredFoot,
                SecondaryPosition = p.SecondaryPosition,
                ContractDurationSeasons = p.ContractDurationSeasons,
                ContractStart = p.ContractStart,
                ContractEnd = p.ContractEnd,
                IsOnTransferList = p.IsOnTransferList,
                MarketValueAmount = p.MarketValueAmount,
                MarketValueCurrency = p.MarketValueCurrency,
                ShirtNumber = p.ShirtNumber,
                Titles = p.Titles,
                Stats = p.Stats,
                CurrentClub = null
            })
            .ToListAsync(ct);
    }
}