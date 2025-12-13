using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Vendors;

public class QueryContextPostgres(IConfiguration configuration): QueryContextBase
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql(BuildConnectionString());
    }

    private string BuildConnectionString()
    {
        string connectionString = configuration.GetConnectionString("Database:ConnectionStrings:DefaultConnection")!;

        return connectionString;
    }
}