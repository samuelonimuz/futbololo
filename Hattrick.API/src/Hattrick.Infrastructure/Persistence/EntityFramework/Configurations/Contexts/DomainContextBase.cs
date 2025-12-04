using Microsoft.EntityFrameworkCore;
using System;

public class DomainContextBase: DbContext
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

    }
    protected DomainContextBase(DbContextOptions options)
        : base(options)
    {
    }

    public DomainContextBase()
    {
    }
}
