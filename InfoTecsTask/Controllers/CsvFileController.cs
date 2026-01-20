using Domain.Interfaces;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace InfoTecsTask.Controllers;

[ApiController]
[Route("api/csv")]
public class CsvFileController : ControllerBase
{
    private readonly ICsvImportService _csvService;
    public CsvFileController(ICsvImportService csvService)
    {
        _csvService = csvService;
    }

    [HttpPost("/upload-csv")]
    public async Task<IResult> UploadCSV([FromForm] IFormFile file, CancellationToken cancellationToken)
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
            return Results.BadRequest($"Ошибка при чтении файла: {ex.Message}");
        }
    }
}
