using Microsoft.AspNetCore.Mvc;
using Domain.Interfaces;
using Domain.Models;

namespace Web.Api.Controllers;

[ApiController]
[Route("api/csv")]
public class CsvFileController(
    ICsvImportService csvService,
    IOutputResultsService outputResultsService,
    IOutputValuesService outputValuesService)
    : ControllerBase
{
    [HttpPost("upload-csv")]
    public async Task<IResult> UploadCsv(IFormFile? file, CancellationToken cancellationToken)
    {
        if (file == null || file.Length == 0)
            return Results.BadRequest("Файл не загружен.");

        await csvService.Upload(file, cancellationToken);
        return Results.Ok("Файл успешно загружен.");
    }

    [HttpGet("results")]
    public async Task<IResult> GetResultsByFilter([FromQuery] ResultFilter filter,
        CancellationToken cancellationToken)
    {
        if (filter.StartDateFrom > filter.StartDateTo ||
            filter.MinAvgValue > filter.MaxAvgValue ||
            filter.MinAvgExecutionTime > filter.MaxAvgExecutionTime)
        {
            return Results.BadRequest("Начало диапазона не может быть больше конца диапазона.");
        }

        var results = await outputResultsService.GetResultsByFilterAsync(filter, cancellationToken);
        return Results.Ok(results);
    }

    [HttpGet("last-10-records")]
    public async Task<IResult> GetLastTenRecords([FromQuery] string fileName, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            return Results.BadRequest("Имя файла обязательно.");

        var resultsList = await outputValuesService.GetLastTenValuesAsync(fileName, cancellationToken);
        return Results.Ok(resultsList);
    }
}
