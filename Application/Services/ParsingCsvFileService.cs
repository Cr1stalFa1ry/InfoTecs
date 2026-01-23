using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.TypeConversion;
using FluentValidation;
using Microsoft.AspNetCore.Http;

using Application.Mappers;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Models;

namespace Application.Services;

public class ParsingCsvFileService : IParsingCsvFileService
{
    private readonly IValidator<CsvRecord> _validator;
    public ParsingCsvFileService(IValidator<CsvRecord> validator)
    {
        _validator = validator;
    }
    public async Task<List<CsvRecord>> ParsingCsvFileAsync(IFormFile file, CancellationToken cancellationToken)
    {
        int countRecords = 0;

        var csvConfig = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            Delimiter = ";",
            HasHeaderRecord = true,

            ReadingExceptionOccurred = args =>
            {
                var ex = args.Exception;
                var row = ex.Context.Parser.Row;
                
                if (ex is TypeConverterException typeEx)
                {
                    var fieldName = typeEx.MemberMapData.Member.Name;
                    var value = typeEx.Text;
                
                    throw new Exception($"Строка {row}: Ошибка в поле '{fieldName}'. Значение '{value}' недопустимо или отсутствует.");
                }

                return false; 
            }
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

                var entity = new ValueEntity
                {
                    Date = record.Date,
                    ExecutionTime = record.ExecutionTime,
                    Value = record.Value
                };

                countRecords++;
            }

            if (countRecords < 1 || countRecords > 10000)
            {
                throw new Exception($"Недопустимое количество строк: {countRecords}. Должно быть от 1 до 10 000.");
            }

            return recordsList;
        }
    }
}
