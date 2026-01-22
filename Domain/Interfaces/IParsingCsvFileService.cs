using System;
using Domain.Models;
using Microsoft.AspNetCore.Http;

namespace Domain.Interfaces;

public interface IParsingCsvFileService
{
    Task<List<CsvRecord>> ParsingCsvFileAsync(IFormFile file, CancellationToken cancellationToken);
}
