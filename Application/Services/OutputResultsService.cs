using Microsoft.EntityFrameworkCore;

using Application.Mappers;
using Domain.Interfaces;
using Domain.Models;

namespace Application.Services;

public class OutputResultsService : IOutputResultsService
{
    private readonly ICsvDbContext _dbContext;
    public OutputResultsService(ICsvDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<ResultModel>> GetResultsByDateAsync(DateTimeOffset begin, DateTimeOffset end, CancellationToken cancellationToken)
    {
        var resultsList = await _dbContext.Results
            .AsNoTracking()
            .Where(r => r.MinDate >= begin && r.MinDate <= end)
            .ToListAsync(cancellationToken);
        
        var mappedList = resultsList.Select(result => result.ToModel()).ToList();

        return mappedList;
    }

    public async Task<List<ResultModel>> GetResultsByExecutionTimeAsync(double begin, double end, CancellationToken cancellationToken)
    {
        var resultsList = await _dbContext.Results
            .AsNoTracking()
            .Where(r => r.AvgExecutionTime >= begin && r.AvgExecutionTime <= end)
            .ToListAsync(cancellationToken);
        
        var mappedList = resultsList.Select(result => result.ToModel()).ToList();

        return mappedList;
    }

    public async Task<List<ResultModel>> GetResultsByNameAsync(string fileName, CancellationToken cancellationToken)
    {
        var resultsList = await _dbContext.Results
            .AsNoTracking()
            .Where(r => r.FileName == fileName)
            .ToListAsync(cancellationToken);
        
        var mappedList = resultsList.Select(result => result.ToModel()).ToList();

        return mappedList;
    }

    public async Task<List<ResultModel>> GetResultsByValueAsync(double begin, double end, CancellationToken cancellationToken)
    {
        var resultsList = await _dbContext.Results
            .AsNoTracking()
            .Where(r => r.AvgValue >= begin && r.AvgValue <= end)
            .ToListAsync(cancellationToken);
        
        var mappedList = resultsList.Select(result => result.ToModel()).ToList();

        return mappedList;
    }
}
