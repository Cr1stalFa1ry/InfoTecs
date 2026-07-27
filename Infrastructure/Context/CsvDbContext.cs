using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Domain.Interfaces;
using Domain.Entities;

namespace Infrastructure.Context;

public class CsvDbContext(DbContextOptions<CsvDbContext> options)
    : DbContext(options)
{
    public DbSet<ValueEntity> Values { get; set; }
    public DbSet<ResultEntity> Results { get; set; }
    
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

        modelBuilder.Entity<ResultEntity>()
            .HasIndex(result => result.FileName)
            .IsUnique();

        base.OnModelCreating(modelBuilder);
    }
}
