using System;
using Domain.Models;

namespace Domain.Interfaces;

public interface IOutputValuesService
{
    Task<List<CsvRecord>> GetLastTenRecordsAsync(string fileName, CancellationToken cancellationToken);
}
