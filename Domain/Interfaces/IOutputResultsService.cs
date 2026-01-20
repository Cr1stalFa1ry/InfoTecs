using Domain.Models;

namespace Domain.Interfaces;

public interface IOutputResultsService
{
    Task<List<ResultModel>> GetResultsByNameAsync(string fileName, CancellationToken cancellationToken);
    Task<List<ResultModel>> GetResultsByDateAsync(DateTimeOffset begin, DateTimeOffset end, CancellationToken cancellationToken);
    Task<List<ResultModel>> GetResultsByValueAsync(double begin, double end, CancellationToken cancellationToken);
    Task<List<ResultModel>> GetResultsByExecutionTimeAsync(double begin, double end, CancellationToken cancellationToken);
    Task<List<ResultModel>> GetResultsLastTen(CancellationToken cancellationToken);
}
