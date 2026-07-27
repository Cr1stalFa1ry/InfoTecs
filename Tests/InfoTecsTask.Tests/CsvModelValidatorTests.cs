using Application.Validators;
using Domain.Models;
using Xunit;

namespace InfoTecsTask.Tests;

public class CsvModelValidatorTests
{
    private readonly CsvModelValidator _validator = new();

    [Fact]
    public void Validate_AcceptsAValidValue()
    {
        var result = _validator.Validate(new ValueModel
        {
            Date = new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero),
            ExecutionTime = 0,
            Value = 0
        });

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData(-0.001, 1)]
    [InlineData(1, -0.001)]
    public void Validate_RejectsNegativeMetrics(double executionTime, double value)
    {
        var result = _validator.Validate(new ValueModel
        {
            Date = new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero),
            ExecutionTime = executionTime,
            Value = value
        });

        Assert.False(result.IsValid);
    }

    [Fact]
    public void Validate_RejectsADateBeforeYear2000()
    {
        var result = _validator.Validate(new ValueModel
        {
            Date = new DateTimeOffset(1999, 12, 31, 23, 59, 59, TimeSpan.Zero),
            ExecutionTime = 1,
            Value = 1
        });

        Assert.False(result.IsValid);
    }
    
    [Fact]
    public void Validate_RejectsADateAfterPresent()
    {
        var result = _validator.Validate(new ValueModel
        {
            Date = new DateTimeOffset(2027, 12, 31, 23, 59, 59, TimeSpan.Zero),
            ExecutionTime = 1,
            Value = 1
        });

        Assert.False(result.IsValid);
    }
}
