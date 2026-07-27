using Microsoft.EntityFrameworkCore;
using Application.Mappers;

using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Context;

namespace Application.Services;

public class OutputValuesService(CsvDbContext dbContext) : IOutputValuesService
{
    public async Task<List<ValueModel>> GetLastTenValuesAsync(string fileName, CancellationToken cancellationToken)
    {
        var result = await dbContext.Results
            .AsNoTracking()
            .Where(r => r.FileName == fileName)
            .Select(r => new { r.Id })
            .SingleOrDefaultAsync(cancellationToken)
            ?? throw new KeyNotFoundException($"Файл '{fileName}' не найден.");

        var lastTen = await dbContext.Values
            .AsNoTracking()
            .Where(v => v.ResultId == result.Id)
            .OrderByDescending(v => v.Date)
            .Take(10)
            .ToListAsync(cancellationToken);

        var mappedValues = lastTen.Select(value => value.ToModel()).ToList();

        return mappedValues; 
    }
}
