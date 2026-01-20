using System;
using Domain.Models;

namespace Domain.Interfaces;

public interface ILoadResultsService
{
    Task LoadResults(List<CsvRecord> recordsList, string fileName, CancellationToken cancellationToken);
}
