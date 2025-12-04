using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;

public class DomainContextPostgres : DomainContextBase
{
    private readonly IConfiguration _configuration;
    public DomainContextPostgres(DbContextOptions<DomainContextPostgres> options, IConfiguration configuration)
        : base(options)
    {
        _configuration = configuration;
    }
    private string BuildConnectionString()
    {
        string connectionString = _configuration.GetConnectionString("Database:ConnectionStrings:DefaultConnection")!;

        return connectionString;
    }
}