using System.Globalization;
using Application.Interfaces;
using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.TypeConversion;
using FluentValidation;
using Microsoft.AspNetCore.Http;

using Application.Mappers;
using Domain.Models;
using Shared;

namespace Application.Services;

public class ParsingCsvFileService(IValidator<ValueModel> validator) : IParsingFileService
{
    private const int MinValues = 1;
    private const int MaxValues = 10_000;

    public async Task<List<ValueModel>> ParsingFileAsync(IFormFile file, CancellationToken cancellationToken)
    {
        var csvConfig = BuildCsvConfiguration();

        var records = new List<ValueModel>();

        using var stream = file.OpenReadStream();
        using var reader = new StreamReader(stream);
        using var csv = new CsvReader(reader, csvConfig);

        csv.Context.RegisterClassMap<CsvValueMap>();

        await foreach (var record in csv.GetRecordsAsync<ValueModel>(cancellationToken))
        {
            if (records.Count >= MaxValues)
            {
                throw new CsvParsingException(
                    $"Недопустимое количество строк: больше {MaxValues}. Должно быть от {MinValues} до {MaxValues}.");
            }

            var validationResult = await validator.ValidateAsync(record, cancellationToken);
            if (!validationResult.IsValid)
            {
                var errors = string.Join(", ", validationResult.Errors.Select(error => error.ErrorMessage));
                throw new CsvParsingException($"Строка {records.Count + 1}: {errors}");
            }

            records.Add(record);
        }

        if (records.Count < MinValues)
        {
            throw new CsvParsingException(
                $"Недопустимое количество строк: {records.Count}. Должно быть от {MinValues} до {MaxValues}.");
        }

        return records;
    }

    private static CsvConfiguration BuildCsvConfiguration() =>
        new(CultureInfo.InvariantCulture)
        {
            Delimiter = ";",
            HasHeaderRecord = true,
            ReadingExceptionOccurred = args =>
            {
                if (args.Exception is TypeConverterException typeConverterException)
                {
                    var row = typeConverterException.Context!.Parser!.Row;
                    var fieldName = typeConverterException.MemberMapData.Member!.Name;
                    var value = typeConverterException.Text;

                    throw new CsvParsingException(
                        $"Строка {row}: ошибка в поле '{fieldName}'. Значение '{value}' недопустимо или отсутствует.");
                }

                return false;
            }
        };
}


public sealed class CsvParsingException : Exception
{
    public CsvParsingException()
    {
    }

    public CsvParsingException(string message) : base(message)
    {
    }

    public CsvParsingException(string message, Exception innerException) : base(message, innerException)
    {
    }
}


