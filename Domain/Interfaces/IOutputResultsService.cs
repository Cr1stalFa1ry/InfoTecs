using Domain.Models;

namespace Domain.Interfaces;

public interface IOutputResultsService
{
    Task<List<ResultModel>> GetResultsByFilterAsync(ResultFilter fileName, CancellationToken cancellationToken);
}
