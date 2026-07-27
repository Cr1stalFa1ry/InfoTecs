using Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

using Application.Mappers;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Context;

namespace Application.Services;

public class RewriteService(
    IParsingFileService parsingCsvFileService,
    CsvDbContext dbContext)
    : IRewriteService
{
    public async Task RewriteDataAsync(IFormFile file, CancellationToken cancellationToken)
    {
        var values = await parsingCsvFileService.ParsingFileAsync(file, cancellationToken);
        
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        var resultId = await RewriteResultAsync(values, file.FileName, cancellationToken);

        await RewriteValuesAsync(values, resultId, cancellationToken);

        await transaction.CommitAsync(cancellationToken);
    }

    /// <summary>
    /// Перезапись result при повторной отправке уже существующего файла
    /// </summary>
    private async Task<int> RewriteResultAsync(List<ValueModel> values, string fileName, CancellationToken cancellationToken)
    {
        var resultId = await dbContext.Results
            .AsNoTracking()
            .Where(r => r.FileName == fileName)
            .Select(r => r.Id)
            .FirstOrDefaultAsync(cancellationToken);

        var recalculated = ResultEntity.CreateEntity(values, fileName);

        await dbContext.Results
            .Where(r => r.Id == resultId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(r => r.TimeDelta, recalculated.TimeDelta)
                .SetProperty(r => r.MinDate, recalculated.MinDate)
                .SetProperty(r => r.AvgExecutionTime, recalculated.AvgExecutionTime)
                .SetProperty(r => r.AvgValue, recalculated.AvgValue)
                .SetProperty(r => r.MedianaByValue, recalculated.MedianaByValue)
                .SetProperty(r => r.MaxValue, recalculated.MaxValue)
                .SetProperty(r => r.MinValue, recalculated.MinValue),
                cancellationToken);

        return resultId;
    }

    /// <summary>
    /// Перезапись values при повторной отправке уже существующего файла
    /// </summary>
    private async Task RewriteValuesAsync(List<ValueModel> values, int resultId, CancellationToken cancellationToken)
    {
        await dbContext.Values
            .Where(v => v.ResultId == resultId)
            .ExecuteDeleteAsync(cancellationToken);

        var valueEntities = values
            .Select(record =>
            {
                var entity = record.ToEntity();
                entity.ResultId = resultId;
                return entity;
            })
            .ToList();

        dbContext.Values.AddRange(valueEntities);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}