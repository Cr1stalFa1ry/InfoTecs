using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

using Application.Mappers;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Models;

namespace Application.Services;

public class RewriteService : IRewriteService
{
    private readonly IParsingCsvFileService _parsingCsvFileService;
    private readonly ICsvDbContext _dbContext;

    public RewriteService(
        IParsingCsvFileService parsingCsvFileService,
        ICsvDbContext dbContext)
    {
        _parsingCsvFileService = parsingCsvFileService;
        _dbContext = dbContext;
    }

    public async Task RewriteDataAsync(IFormFile file, CancellationToken cancellationToken)
    {
        var recordsList = await _parsingCsvFileService.ParsingCsvFileAsync(file, cancellationToken);
        
        var resultId = await RewriteResultAsync(recordsList, file.FileName, cancellationToken);
        
        await RewriteValuesAsync(recordsList, resultId, cancellationToken);
    }

    /// <summary>
    /// Перезапись values при повторной отправке уже существующего файла
    /// </summary>
    private async Task RewriteValuesAsync(List<CsvRecord> recordsList, int resultId, CancellationToken cancellationToken)
    {
        await _dbContext.Values
            .Where(v => v.ResultId == resultId)
            .ExecuteDeleteAsync(cancellationToken);

        var recordEntitiesList = recordsList.Select(r => 
        {
            var entity = r.ToEntity();
            entity.ResultId = resultId;
            return entity;
        }).ToList();

        _dbContext.Values.AddRange(recordEntitiesList);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Перезапись result при повторной отправке уже существующего файла
    /// </summary>
    public async Task<int> RewriteResultAsync(List<CsvRecord> recordsList, string fileName, CancellationToken cancellationToken)
    {
        var resultId = await _dbContext.Results
            .AsNoTracking()
            .Where(r => r.FileName == fileName)
            .Select(r => r.Id)
            .FirstOrDefaultAsync(cancellationToken);

        var result = ResultEntity.CreateEntity(recordsList, fileName);
        
        await _dbContext.Results
            .Where(r => r.Id == resultId)
            .ExecuteUpdateAsync(r => r
                .SetProperty(r => r.TimeDelta, result.TimeDelta)
                .SetProperty(r => r.MinDate, result.MinDate)
                .SetProperty(r => r.AvgExecutionTime, result.AvgExecutionTime)
                .SetProperty(r => r.AvgValue, result.AvgValue)
                .SetProperty(r => r.MedianaByValue, result.MedianaByValue)
                .SetProperty(r => r.MaxValue, result.MaxValue)
                .SetProperty(r => r.MinValue, result.MinValue)
            );

        return resultId;
    }
}