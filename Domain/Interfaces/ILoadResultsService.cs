using System;
using Domain.Models;

namespace Domain.Interfaces;

public interface ILoadResultsService
{
    Task<int> LoadResult(List<CsvRecord> recordsList, string fileName, CancellationToken cancellationToken);
    Task<int> RewriteResult(List<CsvRecord> recordsList, string fileName, CancellationToken cancellationToken);
}
