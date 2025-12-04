using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;

public class QuerycontextPostgres(IConfiguration configuration): QueryContextBase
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
