using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Domain.Interfaces;

public interface ICsvDbContext
{
    DbSet<ValueEntity> Values { get; set; }
    DbSet<ResultEntity> Results { get; set; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    DatabaseFacade Database { get; set; }
}
