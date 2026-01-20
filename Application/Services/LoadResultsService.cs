using System;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Models;

namespace Application.Services;

public class LoadResultsService : ILoadResultsService
{
    private readonly ICsvDbContext _dbContext;
    public LoadResultsService(ICsvDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task LoadResults(List<CsvRecord> recordsList, string fileName, CancellationToken cancellationToken)
    {
        // перед тем как записывать нужно проверить, что не было result с таким же файлом, иначе
        // перезаписать эту запись
        // может еще перенести куда нибудь реализацию нахождения интегральных значений
        //var query = _dbContext.Results;

        var maxDate = recordsList.Select(r => r.Date).Max();
        var minDate = recordsList.Select(r => r.Date).Min();
        var valuesList = recordsList.Select(r => r.Value).OrderBy(v => v).ToList();
        
        // определение медианы
        int count = valuesList.Count;
        double mediana = 0;
        if (count % 2 == 1)
        {
            mediana = valuesList[count / 2];
        }
        else
        {
            mediana = (valuesList[count / 2 - 1] + valuesList[count / 2]) / 2.0;
        }

        var result = new ResultsEntity
        {   
            FileName = fileName,
            TimeDelta = (maxDate - minDate).TotalSeconds,
            MinDate = minDate,
            AvgExecutionTime = recordsList.Select(r => r.ExecutionTime).Average(),
            AvgValue = recordsList.Select(r => r.Value).Average(), // слишком много знаков после запятой, сократи до 3
            MedianaByValue = mediana,
            MaxValue = recordsList.Select(r => r.Value).Max(),
            MinValue = recordsList.Select(r => r.Value).Min()
        };

        _dbContext.Results.Add(result);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
