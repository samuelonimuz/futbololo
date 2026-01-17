using System.Text;
using Aornis;
using Domaincrafters.Application;
using Hattrick.Application.Contracts.Data;
using Hattrick.Application.Contracts.Ports;
using Hattrick.Application.Exceptions;
using Hattrick.Domain.Authentication;
using Hattrick.Domain.Authentication.Managers;
using Microsoft.Extensions.Logging;

namespace Hattrick.Application.Clubs;

public sealed record FindClubByManagerIdInput(string ManagerId);

public class FindClubByManagerId(
    IManagerRepository managerRepo,
    IFindClubWithPlayersByIdQuery query,
    ILogger logger
): IUseCase<FindClubByManagerIdInput, Task<ClubData?>>
{
    public async Task<ClubData?> Execute(FindClubByManagerIdInput input)
    {
        logger.LogInformation($"FindClubByManagerId Usecase Invoked");
        try
        {
            Optional<Manager> manager = await managerRepo.ById(ManagerId.Create(input.ManagerId));
            if (!manager.HasValue) throw new ResourceNotFoundException($"NOT FOUND: manager {input.ManagerId}");
            
            ClubData data = await query.Fetch(manager!.Value.CurrentClubId!.Value) ?? throw new ResourceNotFoundException($"NOT FOUND: club {manager.Value.CurrentClubId.Value}");
            
            return data;
        }
        catch (Exception e)
        {
            logger.LogError(e,
                new StringBuilder().Append("An error occurred during finding club by managerId ")
                    .Append(input.ManagerId)
                    .ToString());
            throw;
        }
    }
}