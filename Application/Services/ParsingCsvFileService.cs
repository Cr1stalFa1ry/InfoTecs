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
            HeaderValidated = args =>
            {
                if (args.InvalidHeaders.Length == 0)
                    return;

                var invalidHeaders = string.Join(", ", args.InvalidHeaders.Select(header =>
                    string.Join("/", header.Names)));
                throw new CsvParsingException(
                    $"CSV содержит отсутствующие или неверные заголовки: {invalidHeaders}. Ожидаются: Date;ExecutionTime;Value.");
            },
            MissingFieldFound = args =>
            {
                var fieldName = args.HeaderNames?.FirstOrDefault() ?? $"поле с индексом {args.Index}";
                var missingFieldRow = args.Context!.Parser!.Row;
                throw new CsvParsingException($"Строка {missingFieldRow}: отсутствует обязательное поле '{fieldName}'.");
            },
            BadDataFound = args =>
            {
                var badDataRow = args.Context!.Parser!.Row;
                throw new CsvParsingException($"Строка {badDataRow}: CSV содержит некорректные данные.");
            },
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

                var errorRow = args.Exception.Context?.Parser?.Row;
                var rowDescription = errorRow is null ? string.Empty : $" в строке {errorRow}";
                throw new CsvParsingException(
                    $"Не удалось прочитать CSV{rowDescription}. Проверьте структуру файла и значения полей.",
                    args.Exception);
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
