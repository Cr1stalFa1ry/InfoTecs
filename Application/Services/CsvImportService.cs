using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Models;
using FluentValidation;
using Microsoft.AspNetCore.Http;

namespace Application.Services;

public class CsvImportService : ICsvImportService
{
    private readonly ICsvDbContext _dbContext;
    private readonly IValidator<CsvFile> _validator;
    public CsvImportService(ICsvDbContext dbContext, IValidator<CsvFile> validator)
    {
        _dbContext = dbContext;
        _validator = validator;
    }
    public async Task Upload(IFormFile file, CancellationToken cancellationToken)
    {
        int countRecords = 0;

        var csvConfig = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            Delimiter = ";", 
            HasHeaderRecord = true, 
        };
        
        using (var stream = file.OpenReadStream())
        using (var reader = new StreamReader(stream))
        using (var csv = new CsvReader(reader, csvConfig))
        {
            await foreach (var record in csv.GetRecordsAsync<CsvFile>(cancellationToken))
            {
                var result = await _validator.ValidateAsync(record, cancellationToken);
                if (!result.IsValid)
                {
                    var errorMsg = string.Join(", ", result.Errors.Select(e => e.ErrorMessage));
                    throw new Exception($"Ошибка в данных: {errorMsg}");
                }

                var entity = new ValuesEntity
                {
                    Date = record.Date,
                    ExecutionTime = record.ExecutionTime,
                    Value = record.Value
                };

                _dbContext.Values.Add(entity);
                countRecords++;
            }

            if (countRecords < 1 || countRecords > 10000)
            {
                throw new Exception($"Недопустимое количество строк: {countRecords}. Должно быть от 1 до 10 000.");
            }
        
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
