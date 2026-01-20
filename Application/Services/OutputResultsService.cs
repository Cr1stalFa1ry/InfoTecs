using Domain.Interfaces;
using Domain.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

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
        
        // либо сделай метод расширения, либо через авто маппер
        var mappedList = resultsList.Select(r => ResultModel.CreateModel(r)).ToList();

        return mappedList;
    }

    public async Task<List<ResultModel>> GetResultsByExecutionTimeAsync(double begin, double end, CancellationToken cancellationToken)
    {
        var resultsList = await _dbContext.Results
            .AsNoTracking()
            .Where(r => r.AvgExecutionTime >= begin && r.AvgExecutionTime <= end)
            .ToListAsync(cancellationToken);
        
        // либо сделай метод расширения, либо через авто маппер
        var mappedList = resultsList.Select(r => ResultModel.CreateModel(r)).ToList();

        return mappedList;
    }

    public async Task<List<ResultModel>> GetResultsByNameAsync(string fileName, CancellationToken cancellationToken)
    {
        var resultsList = await _dbContext.Results
            .AsNoTracking()
            .Where(r => r.FileName == fileName)
            .ToListAsync(cancellationToken);
        
        // либо сделай метод расширения, либо через авто маппер
        var mappedList = resultsList.Select(r => ResultModel.CreateModel(r)).ToList();

        return mappedList;
    }

    public async Task<List<ResultModel>> GetResultsByValueAsync(double begin, double end, CancellationToken cancellationToken)
    {
        var resultsList = await _dbContext.Results
            .AsNoTracking()
            .Where(r => r.AvgValue >= begin && r.AvgValue <= end)
            .ToListAsync(cancellationToken);
        
        // либо сделай метод расширения, либо через авто маппер
        var mappedList = resultsList.Select(r => ResultModel.CreateModel(r)).ToList();

        return mappedList;
    }

    /// <summary>
    /// тут надо бы сделать пагинацию, и чет не понял я тз по 3 методу, крч закинь в нейронку
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task<List<ResultModel>> GetResultsLastTen(CancellationToken cancellationToken)
    {
        var resultsList = await _dbContext.Results
            .AsNoTracking()
            .OrderBy(r => r.MinDate)
            .OrderBy(r => r.FileName)
            .Take(10)
            .ToListAsync(cancellationToken);   

        var mappedList = resultsList.Select(r => ResultModel.CreateModel(r)).ToList();

        return mappedList; 
    }
}
