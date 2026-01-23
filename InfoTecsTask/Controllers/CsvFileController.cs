using Microsoft.AspNetCore.Mvc;
using Domain.Interfaces;

namespace InfoTecsTask.Controllers;

[ApiController]
[Route("api/csv")]
public class CsvFileController : ControllerBase
{
    private readonly ICsvImportService _csvService;
    private readonly IOutputResultsService _outputResultsService;
    private readonly IOutputValuesService _outputValuesService;
    public CsvFileController(
        ICsvImportService csvService, 
        IOutputResultsService outputResultsService,
        IOutputValuesService outputValuesService)
    {
        _csvService = csvService;
        _outputResultsService = outputResultsService;
        _outputValuesService = outputValuesService;
    }

    [HttpPost("/upload-csv")]
    public async Task<IResult> UploadCsv(IFormFile file, CancellationToken cancellationToken)
    {
        if (file == null || file.Length == 0)
            return Results.BadRequest("Файл не загружен.");

        try
        {
            await _csvService.Upload(file, cancellationToken);
            return Results.Ok("Файл успешно загружен.");
        }
        catch (Exception ex)
        {
            return Results.BadRequest($"Не валидный файл: {ex.Message}");
        }
    }

    [HttpGet("/get-results-by-name")]
    public async Task<IResult> GetResultsByFileName([FromQuery] string fileName, CancellationToken cancellationToken)
    {
        if (fileName.Length == 0 || fileName == null)
            return Results.BadRequest("Введено пустое имя файла.");
        
        try
        {
            var resultsList = await _outputResultsService.GetResultsByNameAsync(fileName, cancellationToken);
            return Results.Ok(resultsList);
        }
        catch (Exception ex)
        {
            return Results.InternalServerError($"Ошибка при выводе записей results: {ex.Message}");
        }
    }

    [HttpGet("/get-results-by-avg_value")]
    public async Task<IResult> GetResultsByAvgValue(
        [FromQuery] double begin, 
        [FromQuery] double end, 
        CancellationToken cancellationToken)
    {        
        try
        {
            var resultsList = await _outputResultsService.GetResultsByValueAsync(begin, end, cancellationToken);
            return Results.Ok(resultsList);
        }
        catch (Exception ex)
        {
            return Results.InternalServerError($"Ошибка при выводе записей results: {ex.Message}");
        }
    }

    [HttpGet("/get-results-by-avg_execution_time")]
    public async Task<IResult> GetResultsByAvgExecutionTime(
        [FromQuery] double begin, 
        [FromQuery] double end, 
        CancellationToken cancellationToken)
    {        
        try
        {
            var resultsList = await _outputResultsService.GetResultsByExecutionTimeAsync(begin, end, cancellationToken);
            return Results.Ok(resultsList);
        }
        catch (Exception ex)
        {
            return Results.InternalServerError($"Ошибка при выводе записей results: {ex.Message}");
        }
    }

    [HttpGet("/get-results-by-date")]
    public async Task<IResult> GetResultsByDate(
        [FromQuery] DateTimeOffset begin, 
        [FromQuery] DateTimeOffset end, 
        CancellationToken cancellationToken)
    {        
        try
        {
            var resultsList = await _outputResultsService.GetResultsByDateAsync(begin, end, cancellationToken);
            return Results.Ok(resultsList);
        }
        catch (Exception ex)
        {
            return Results.InternalServerError($"Ошибка при выводе записей results: {ex.Message}");
        }
    }

    [HttpGet("/get-last-10-records")]
    public async Task<IResult> GetLastTenRecords([FromQuery] string fileName, CancellationToken cancellationToken)
    {
        try
        {
            var resultsList = await _outputValuesService.GetLastTenRecordsAsync(fileName, cancellationToken);
            return Results.Ok(resultsList);
        }
        catch (Exception ex)
        {
            return Results.InternalServerError($"Не удалось получить последние 10 записей: {ex.Message}");
        }
    }
}
