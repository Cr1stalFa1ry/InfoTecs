using Microsoft.EntityFrameworkCore;
using Application.Mappers;

using Domain.Interfaces;
using Domain.Models;

namespace Application.Services;

public class OutputValuesService : IOutputValuesService
{
    private readonly ICsvDbContext _dbContext;
    public OutputValuesService(ICsvDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<CsvRecord>> GetLastTenRecordsAsync(string fileName, CancellationToken cancellationToken)
    {
        var resultId = await _dbContext.Results
            .AsNoTracking()
            .Where(r => r.FileName == fileName)
            .Select(r => r.Id)
            .FirstOrDefaultAsync(cancellationToken);

        var lastTen = await _dbContext.Values
            .AsNoTracking()
            .Where(v => v.ResultId == resultId)
            .OrderByDescending(v => v.Date)
            .Take(10)
            .ToListAsync(cancellationToken);

        var mappedLastTen = lastTen.Select(value => value.ToModel()).ToList();

        return mappedLastTen; 
    }
}
