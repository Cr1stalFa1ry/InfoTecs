using Application.Interfaces;
using Application.Services;
using Application.Validators;
using Microsoft.AspNetCore.Http;
using Xunit;

namespace InfoTecsTask.Tests;

public class ParsingCsvFileServiceTests
{
    private readonly IParsingFileService _service = new ParsingCsvFileService(new CsvModelValidator());

    [Fact]
    public async Task ParsingFileAsync_ParsesAValidCsv()
    {
        var file = CreateFile("Date;ExecutionTime;Value\n2025-01-01T12-30-45.5000Z;0.5;20.75\n");

        var values = await _service.ParsingFileAsync(file, CancellationToken.None);

        var value = Assert.Single(values);
        Assert.Equal(0.5, value.ExecutionTime);
        Assert.Equal(20.75, value.Value);
    }

    [Fact]
    public async Task ParsingFileAsync_RejectsAnInvalidRecord()
    {
        var file = CreateFile("Date;ExecutionTime;Value\n2025-01-01T12-30-45.5000Z;-0.5;20.75\n");

        await Assert.ThrowsAsync<CsvParsingException>(() => _service.ParsingFileAsync(file, CancellationToken.None));
    }

    [Fact]
    public async Task ParsingFileAsync_RejectsAnEmptyCsv()
    {
        var file = CreateFile("Date;ExecutionTime;Value\n");

        await Assert.ThrowsAsync<CsvParsingException>(() => _service.ParsingFileAsync(file, CancellationToken.None));
    }

    [Fact]
    public async Task ParsingFileAsync_RejectsCsvWithInvalidHeaders()
    {
        var file = CreateFile("When;Duration;Metric\n2025-01-01T12-30-45.5000Z;0.5;20.75\n");

        var exception = await Assert.ThrowsAsync<CsvParsingException>(
            () => _service.ParsingFileAsync(file, CancellationToken.None));

        Assert.Contains("заголовки", exception.Message);
    }

    [Fact]
    public async Task ParsingFileAsync_RejectsARecordWithAMissingValue()
    {
        var file = CreateFile("Date;ExecutionTime;Value\n2025-01-01T12-30-45.5000Z;;20.75\n");

        await Assert.ThrowsAsync<CsvParsingException>(() => _service.ParsingFileAsync(file, CancellationToken.None));
    }

    private static IFormFile CreateFile(string content)
    {
        var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(content));
        return new FormFile(stream, 0, stream.Length, "file", "values.csv");
    }
}
