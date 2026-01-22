using Domain.Entities;
using Domain.Interfaces;
using Domain.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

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

    /// <summary>
    /// Перезапись result при повторной отправке уже существующего файла
    /// </summary>
    public async Task<int> RewriteResult(List<CsvRecord> recordsList, string fileName, CancellationToken cancellationToken)
    {
        var result = ResultEntity.CreateEntity(recordsList, fileName);
        
        await _dbContext.Results
            .Where(r => r.FileName == fileName)
            .ExecuteUpdateAsync(r => r
                .SetProperty(r => r.TimeDelta, result.TimeDelta)
                .SetProperty(r => r.MinDate, result.MinDate)
                .SetProperty(r => r.AvgExecutionTime, result.AvgExecutionTime)
                .SetProperty(r => r.AvgValue, result.AvgValue)
                .SetProperty(r => r.MedianaByValue, result.MedianaByValue)
                .SetProperty(r => r.MaxValue, result.MaxValue)
                .SetProperty(r => r.MinValue, result.MinValue)
            );

        var resultId = await _dbContext.Results
            .Where(r => r.FileName == fileName)
            .Select(r => r.Id)
            .FirstOrDefaultAsync(cancellationToken);

        return resultId;
    }
}
