using System.Globalization;
using Application.Mappers;
using CsvHelper;
using CsvHelper.Configuration;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Models;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Application.Services;

public class CsvImportService : ICsvImportService
{
    private readonly ICsvDbContext _dbContext;
    private readonly IParsingCsvFileService _parsingCsvFileService;
    private readonly ILoadResultsService _loadResultsService;
    private readonly IRewriteService _rewriteService;
    public CsvImportService(
        ICsvDbContext dbContext,
        IParsingCsvFileService parsingCsvFileService,
        ILoadResultsService loadResultsService,
        IRewriteService rewriteService)
    {
        _dbContext = dbContext;
        _parsingCsvFileService = parsingCsvFileService;
        _loadResultsService = loadResultsService;
        _rewriteService = rewriteService;
    }
    public async Task Upload(IFormFile file, CancellationToken cancellationToken)
    {
        var exists = await _dbContext.Results
            .AsNoTracking()
            .AnyAsync(r => r.FileName == file.FileName);

        // если существует файл с тем же именем, то перезаписываем result по данному файлу и все записис, которые относятся к этому файлу
        if (exists)
        {
            await _rewriteService.RewriteDataAsync(file, cancellationToken);
            return;
        }

        var recordsList = await _parsingCsvFileService.ParsingCsvFileAsync(file, cancellationToken);

        var resultId = await _loadResultsService.LoadResult(recordsList, file.FileName, cancellationToken);
        
        var valueEntities = recordsList.Select(r =>
        {
            var entity = CsvRecord.ToEntity(r);
            entity.ResultId = resultId;
            return entity;

        }).ToList();
        _dbContext.Values.AddRange(valueEntities);
        
        await _dbContext.SaveChangesAsync(cancellationToken);
        
    }
}
