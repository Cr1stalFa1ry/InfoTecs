using Domain.Entities;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Context;

namespace Application.Services;

public class LoadResultsService(CsvDbContext dbContext) : ILoadResultsService
{
    public async Task<int> LoadResult(List<ValueModel> recordsList, string fileName, CancellationToken cancellationToken)
    {
        var newResult = ResultEntity.CreateEntity(recordsList, fileName);

        dbContext.Results.Add(newResult);
        await dbContext.SaveChangesAsync(cancellationToken);

        return newResult.Id;
    }
}
