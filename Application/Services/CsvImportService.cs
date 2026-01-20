using System.Globalization;
using Application.Mappers;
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
    private readonly IValidator<CsvRecord> _validator;
    private readonly ILoadResultsService _loadResultsService;
    public CsvImportService(
        ICsvDbContext dbContext, 
        IValidator<CsvRecord> validator, 
        ILoadResultsService loadResultsService)
    {
        _dbContext = dbContext;
        _validator = validator;
        _loadResultsService = loadResultsService;
    }
    public async Task Upload(IFormFile file, CancellationToken cancellationToken)
    {
        int countRecords = 0;

        var csvConfig = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            Delimiter = ";", 
            HasHeaderRecord = true, 
        };

        var recordsList = new List<CsvRecord>();
        
        using (var stream = file.OpenReadStream())
        using (var reader = new StreamReader(stream))
        using (var csv = new CsvReader(reader, csvConfig))
        {
            csv.Context.RegisterClassMap<CsvRecordMap>();

            await foreach (var record in csv.GetRecordsAsync<CsvRecord>(cancellationToken))
            {
                recordsList.Add(record);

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
            await _loadResultsService.LoadResults(recordsList, file.FileName, cancellationToken);
        }
    }
}
