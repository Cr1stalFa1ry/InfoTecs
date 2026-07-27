using Application.Interfaces;
using Microsoft.AspNetCore.Http;

using Application.Mappers;
using Domain.Interfaces;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Application.Services;

public class CsvImportService(
    CsvDbContext dbContext,
    IParsingFileService parsingCsvFileService,
    ILoadResultsService loadResultsService,
    IRewriteService rewriteService)
    : ICsvImportService
{
    public async Task Upload(IFormFile file, CancellationToken cancellationToken)
    {
        var fileAlreadyExists = await dbContext.Results
            .AsNoTracking()
            .AnyAsync(r => r.FileName == file.FileName, cancellationToken);
        
        if (fileAlreadyExists)
        {
            await rewriteService.RewriteDataAsync(file, cancellationToken);
            return;
        }

        await ImportNewFileAsync(file, cancellationToken);
    }

    private async Task ImportNewFileAsync(IFormFile file, CancellationToken cancellationToken)
    {
        var records = await parsingCsvFileService.ParsingFileAsync(file, cancellationToken);
        
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        var resultId = await loadResultsService.LoadResult(records, file.FileName, cancellationToken);

        var mappedValues = records
            .Select(record =>
            {
                var entity = record.ToEntity();
                entity.ResultId = resultId;
                return entity;
            })
            .ToList();

        dbContext.Values.AddRange(mappedValues);
        await dbContext.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);
    }
}