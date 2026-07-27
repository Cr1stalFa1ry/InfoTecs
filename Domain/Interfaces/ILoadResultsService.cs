using System;
using Domain.Models;

namespace Domain.Interfaces;

public interface ILoadResultsService
{
    Task<int> LoadResult(List<ValueModel> recordsList, string fileName, CancellationToken cancellationToken);
}
