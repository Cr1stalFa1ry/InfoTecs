using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Domain.Entities;

namespace Domain.Interfaces;

public interface ICsvDbContext
{
    DbSet<ValuesEntity> Values { get; set; }
    DbSet<ResultsEntity> Results { get; set; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    DatabaseFacade Database { get; set; }
}
