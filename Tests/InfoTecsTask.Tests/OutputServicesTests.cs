using Application.Services;
using Domain.Entities;
using Domain.Models;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace InfoTecsTask.Tests;

public class OutputServicesTests
{
    [Fact]
    public async Task CsvDbContext_ConfiguresAUniqueIndexForFileName()
    {
        await using var context = CreateContext();

        var index = context.Model.FindEntityType(typeof(ResultEntity))!
            .GetIndexes()
            .Single(candidate => candidate.Properties.Single().Name == nameof(ResultEntity.FileName));

        Assert.True(index.IsUnique);
    }

    [Fact]
    public async Task GetLastTenValuesAsync_ThrowsWhenFileDoesNotExist()
    {
        await using var context = CreateContext();
        var service = new OutputValuesService(context);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => service.GetLastTenValuesAsync("missing.csv", CancellationToken.None));
    }

    [Fact]
    public async Task GetLastTenValuesAsync_ReturnsTenNewestValues()
    {
        await using var context = CreateContext();
        var result = new ResultEntity { FileName = "values.csv" };
        context.Results.Add(result);
        await context.SaveChangesAsync();

        context.Values.AddRange(Enumerable.Range(1, 12).Select(index => new ValueEntity
        {
            ResultId = result.Id,
            Date = new DateTimeOffset(2025, 1, 1, 0, index, 0, TimeSpan.Zero),
            ExecutionTime = index,
            Value = index
        }));
        await context.SaveChangesAsync();

        var values = await new OutputValuesService(context)
            .GetLastTenValuesAsync("values.csv", CancellationToken.None);

        Assert.Equal(10, values.Count);
        Assert.Equal(12, values.First().Value);
        Assert.Equal(3, values.Last().Value);
    }

    [Fact]
    public async Task GetResultsByFilterAsync_AppliesAllSpecifiedFilters()
    {
        await using var context = CreateContext();
        context.Results.AddRange(
            new ResultEntity
            {
                FileName = "daily-report.csv",
                MinDate = new DateTimeOffset(2025, 1, 10, 0, 0, 0, TimeSpan.Zero),
                AvgValue = 15,
                AvgExecutionTime = 2
            },
            new ResultEntity
            {
                FileName = "other.csv",
                MinDate = new DateTimeOffset(2025, 2, 10, 0, 0, 0, TimeSpan.Zero),
                AvgValue = 30,
                AvgExecutionTime = 4
            });
        await context.SaveChangesAsync();

        var values = await new OutputResultsService(context).GetResultsByFilterAsync(new ResultFilter
        {
            FileName = "report",
            StartDateFrom = new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero),
            StartDateTo = new DateTimeOffset(2025, 1, 31, 0, 0, 0, TimeSpan.Zero),
            MinAvgValue = 10,
            MaxAvgValue = 20,
            MinAvgExecutionTime = 1,
            MaxAvgExecutionTime = 3
        }, CancellationToken.None);

        var value = Assert.Single(values);
        Assert.Equal("daily-report.csv", value.FileName);
    }

    private static CsvDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<CsvDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new CsvDbContext(options);
    }
}
