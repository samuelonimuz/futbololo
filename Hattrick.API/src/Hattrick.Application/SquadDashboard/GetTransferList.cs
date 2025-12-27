using Domaincrafters.Application;
using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Microsoft.Extensions.Logging;

namespace Hattrick.Application.SquadDashboard;


public sealed record GetTransferListInput;

public sealed class GetTransferList(
    IGetTransferListQuery query
) : IUseCase<GetTransferListInput, Task<IReadOnlyList<PlayerData>>>
{
    public Task<IReadOnlyList<PlayerData>> Execute(GetTransferListInput _)
        => query.Fetch();
}