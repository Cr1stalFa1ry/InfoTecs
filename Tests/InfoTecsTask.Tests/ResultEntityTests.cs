using Domain.Entities;
using Domain.Models;
using Xunit;

namespace InfoTecsTask.Tests;

public class ResultEntityTests
{
    [Fact]
    public void CreateEntity_CalculatesAllAggregates_ForAnEvenNumberOfValues()
    {
        var values = new List<ValueModel>
        {
            new() { Date = new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero), ExecutionTime = 1, Value = 10 },
            new() { Date = new DateTimeOffset(2025, 1, 1, 0, 0, 5, TimeSpan.Zero), ExecutionTime = 2, Value = 40 },
            new() { Date = new DateTimeOffset(2025, 1, 1, 0, 0, 10, TimeSpan.Zero), ExecutionTime = 4, Value = 20 },
            new() { Date = new DateTimeOffset(2025, 1, 1, 0, 0, 15, TimeSpan.Zero), ExecutionTime = 5, Value = 30 }
        };

        var result = ResultEntity.CreateEntity(values, "values.csv");

        Assert.Equal("values.csv", result.FileName);
        Assert.Equal(15, result.TimeDelta);
        Assert.Equal(values[0].Date, result.MinDate);
        Assert.Equal(3, result.AvgExecutionTime);
        Assert.Equal(25, result.AvgValue);
        Assert.Equal(25, result.MedianaByValue);
        Assert.Equal(40, result.MaxValue);
        Assert.Equal(10, result.MinValue);
    }

    [Fact]
    public void CreateEntity_CalculatesMedian_ForAnOddNumberOfValues()
    {
        var values = new List<ValueModel>
        {
            new() { Date = DateTimeOffset.UtcNow, ExecutionTime = 1, Value = 9 },
            new() { Date = DateTimeOffset.UtcNow, ExecutionTime = 1, Value = 1 },
            new() { Date = DateTimeOffset.UtcNow, ExecutionTime = 1, Value = 5 }
        };

        var result = ResultEntity.CreateEntity(values, "values.csv");

        Assert.Equal(5, result.MedianaByValue);
    }
}
