using Domain.Interfaces;
using Domain.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

public class RewriteService : IRewriteService
{
    private readonly ILoadResultsService _loadResultService;
    private readonly IParsingCsvFileService _parsingCsvFileService;
    private readonly ICsvDbContext _dbContext;

    public RewriteService(
        ILoadResultsService loadResultService, 
        IParsingCsvFileService parsingCsvFileService,
        ICsvDbContext dbContext)
    {
        _parsingCsvFileService = parsingCsvFileService;
        _loadResultService = loadResultService;
        _dbContext = dbContext;
    }

    public async Task RewriteDataAsync(IFormFile file, CancellationToken cancellationToken)
    {
        var recordsList = await _parsingCsvFileService.ParsingCsvFileAsync(file, cancellationToken);
        
        var resultId = await _loadResultService.RewriteResult(recordsList, file.FileName, cancellationToken);
        
        await RewriteValues(recordsList, resultId, cancellationToken);
    }

    private async Task RewriteValues(List<CsvRecord> recordsList, int resultId, CancellationToken cancellationToken)
    {
        await _dbContext.Values
            .Where(v => v.ResultId == resultId)
            .ExecuteDeleteAsync(cancellationToken);

        var recordEntitiesList = recordsList.Select(r => 
        {
            var entity = CsvRecord.ToEntity(r);
            entity.ResultId = resultId;
            return entity;
        }).ToList();

        _dbContext.Values.AddRange(recordEntitiesList);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}