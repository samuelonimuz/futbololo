using Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;

namespace Hattrick.Infrastructure.Persistence.EntityFramework.Configurations.Vendors;

public class DomainContextPostgres : DomainContextBase
{
    private readonly IConfiguration _configuration;

    public DomainContextPostgres(
        DbContextOptions<DomainContextPostgres> options,
        IConfiguration configuration)
        : base(options)
    {
        _configuration = configuration;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);

        //PendingModelChangesWarning as an exception for debuging
        optionsBuilder.ConfigureWarnings(w =>
            w.Ignore(RelationalEventId.PendingModelChangesWarning));

    }

    private string BuildConnectionString()
    {
        return _configuration.GetConnectionString("ConnectionStrings:Database:ConnectionString")!;
    }
}