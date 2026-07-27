using Application.Mappers;
using Microsoft.EntityFrameworkCore;

using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Context;

namespace Application.Services;

public class OutputResultsService(CsvDbContext dbContext) : IOutputResultsService
{
    public async Task<List<ResultModel>> GetResultsByFilterAsync(ResultFilter filter, CancellationToken cancellationToken)
    {
        var query = dbContext.Results.AsNoTracking().AsQueryable();

        // Фильтр по имени файла
        if (!string.IsNullOrWhiteSpace(filter.FileName))
        {
            query = query.Where(r => r.FileName.Contains(filter.FileName));
        }

        // Диапазон дат
        if (filter.StartDateFrom.HasValue)
        {
            query = query.Where(r => r.MinDate >= filter.StartDateFrom.Value);
        }
        if (filter.StartDateTo.HasValue)
        {
            query = query.Where(r => r.MinDate <= filter.StartDateTo.Value);
        }

        // Диапазон среднего показателя
        if (filter.MinAvgValue.HasValue)
        {
            query = query.Where(r => r.AvgValue >= filter.MinAvgValue.Value);
        }
        if (filter.MaxAvgValue.HasValue)
        {
            query = query.Where(r => r.AvgValue <= filter.MaxAvgValue.Value);
        }

        // Диапазон времени выполнения
        if (filter.MinAvgExecutionTime.HasValue)
        {
            query = query.Where(r => r.AvgExecutionTime >= filter.MinAvgExecutionTime.Value);
        }
        if (filter.MaxAvgExecutionTime.HasValue)
        {
            query = query.Where(r => r.AvgExecutionTime <= filter.MaxAvgExecutionTime.Value);
        }

        var results = await query.ToListAsync(cancellationToken);

        return results.Select(result => result.ToModel()).ToList();
    }
}
