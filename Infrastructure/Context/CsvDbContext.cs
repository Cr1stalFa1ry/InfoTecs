using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Domain.Entities;
using Domain.Interfaces;

namespace Infrastructure.Context;

public class CsvDbContext(DbContextOptions<CsvDbContext> options)
    : DbContext(options), ICsvDbContext
{
    public DbSet<ValuesEntity> Values { get; set; }
    public DbSet<ResultsEntity> Results { get; set; }
    DatabaseFacade ICsvDbContext.Database { get => Database; set => throw new NotImplementedException(); }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ValuesEntity>()
            .Property(s => s.Id)
            .ValueGeneratedOnAdd();
        
        modelBuilder.Entity<ResultsEntity>()
            .Property(s => s.Id)
            .ValueGeneratedOnAdd();

        base.OnModelCreating(modelBuilder);
    }
}
