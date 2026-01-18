using Aornis;
using Domaincrafters.Application;
using Hattrick.Application.Authentication.ResultDTOs;
using Hattrick.Domain.Authentication;
using Hattrick.Domain.Authentication.Managers;
using Hattrick.Domain.Authentication.Users;
using Hattrick.Domain.Shared;
using Microsoft.Extensions.Logging;

namespace Hattrick.Application.Authentication;

public sealed record CreateManagerInput(
    string UserId,
    string DisplayName,
    string CountryCode,
    string CountryName,
    string? ProfilePictureUrl
);

public sealed class CreateManager(
    IManagerRepository managerRepository,
    IUnitOfWork uow,
    ILogger<CreateManager> logger
) : IUseCase<CreateManagerInput, Task<ManagerCreationResult>>
{
    public async Task<ManagerCreationResult> Execute(CreateManagerInput input)
    {
        ValidateInput(input);

        UserId userId = UserId.Create(input.UserId);

        Optional<Manager> existing = await managerRepository.GetByUserIdAsync(userId);
        if (existing.HasValue)
        {
            logger.LogInformation(
                "Manager already exists for user {UserId}. Returning existing manager id {ManagerId}.",
                input.UserId,
                existing.Value.Id.Value
            );

            return new ManagerCreationResult(existing.Value.Id.Value);
        }

        Manager manager = CreateFromInput(input, userId);

        await managerRepository.Save(manager);
        await uow.Do();

        logger.LogInformation(
            "Manager created. UserId={UserId}, ManagerId={ManagerId}",
            input.UserId,
            manager.Id.Value
        );

        return new ManagerCreationResult(manager.Id.Value);
    }
    
    // static because it does not depend on instance state and doesnt access internal fields
    private static Manager CreateFromInput(CreateManagerInput input, UserId userId)
    {
        Country nationality = Country.Create(input.CountryName, input.CountryCode);

        Manager manager = Manager.Create(
            userId: userId,
            displayName: input.DisplayName,
            nationality: nationality,
            profilePictureUrl: input.ProfilePictureUrl
        );
        return manager;
    }

    private static void ValidateInput(CreateManagerInput input)
    {
        if (string.IsNullOrWhiteSpace(input.UserId))
            throw new ArgumentException($"{nameof(input.UserId)} is required.", nameof(input.UserId));

        if (!Guid.TryParse(input.UserId, out _))
            throw new ArgumentException($"{nameof(input.UserId)} must be a valid GUID.", nameof(input.UserId));
        
        if (string.IsNullOrWhiteSpace(input.DisplayName))
            throw new ArgumentException($"{nameof(input.DisplayName)} is required.", nameof(input.DisplayName));

        if (string.IsNullOrWhiteSpace(input.CountryCode))
            throw new ArgumentException($"{nameof(input.CountryCode)} is required.", nameof(input.CountryCode));

        if (string.IsNullOrWhiteSpace(input.CountryName))
            throw new ArgumentException($"{nameof(input.CountryName)} is required.", nameof(input.CountryName));
    }
}