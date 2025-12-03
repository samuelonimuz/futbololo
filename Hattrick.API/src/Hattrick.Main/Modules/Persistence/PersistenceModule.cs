using System;

namespace Hattrick.Main.Modules.Persistence;

public static class PersistenceModule
{
    public static IServiceCollection AddPersistenceModule(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        return services.AddEntityFrameworkServices(configuration);
    }
}