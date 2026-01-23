using Domain.Entities;
using Domain.Interfaces;
using Domain.Models;

namespace Application.Services;

public class LoadResultsService : ILoadResultsService
{
    private readonly ICsvDbContext _dbContext;
    public LoadResultsService(ICsvDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<int> LoadResult(List<CsvRecord> recordsList, string fileName, CancellationToken cancellationToken)
    {
        var newResult = ResultEntity.CreateEntity(recordsList, fileName);

        _dbContext.Results.Add(newResult);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return newResult.Id;
    }
}
