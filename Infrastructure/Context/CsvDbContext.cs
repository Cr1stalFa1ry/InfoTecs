using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Domain.Interfaces;
using Domain.Entities;

namespace Infrastructure.Context;

public class CsvDbContext(DbContextOptions<CsvDbContext> options)
    : DbContext(options), ICsvDbContext
{
    public DbSet<ValueEntity> Values { get; set; }
    public DbSet<ResultEntity> Results { get; set; }
    DatabaseFacade ICsvDbContext.Database { get => Database; set => throw new NotImplementedException(); }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ValueEntity>()
            .HasOne(v => v.Result)
            .WithMany(r => r.Values)
            .HasForeignKey(v => v.ResultId)
            .OnDelete(DeleteBehavior.Cascade);
        
        modelBuilder.Entity<ValueEntity>()
            .Property(s => s.Id)
            .ValueGeneratedOnAdd();
        
        modelBuilder.Entity<ResultEntity>()
            .Property(s => s.Id)
            .ValueGeneratedOnAdd();

        base.OnModelCreating(modelBuilder);
    }
}
