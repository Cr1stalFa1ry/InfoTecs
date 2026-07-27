using Domain.Interfaces;
using Domain.Models;
using Microsoft.AspNetCore.Http;
using Web.Api.Controllers;
using Xunit;

namespace InfoTecsTask.Tests;

public class CsvFileControllerTests
{
    [Fact]
    public async Task GetResultsByFilter_ReturnsBadRequest_WhenAnyRangeIsInverted()
    {
        var controller = CreateController();

        var response = await controller.GetResultsByFilter(new ResultFilter
        {
            MinAvgValue = 10,
            MaxAvgValue = 1
        }, CancellationToken.None);

        var status = Assert.IsAssignableFrom<IStatusCodeHttpResult>(response);
        Assert.Equal(StatusCodes.Status400BadRequest, status.StatusCode);
    }

    [Fact]
    public async Task GetLastTenRecords_ReturnsBadRequest_WhenFileNameIsMissing()
    {
        var controller = CreateController();

        var response = await controller.GetLastTenRecords("", CancellationToken.None);

        var status = Assert.IsAssignableFrom<IStatusCodeHttpResult>(response);
        Assert.Equal(StatusCodes.Status400BadRequest, status.StatusCode);
    }

    private static CsvFileController CreateController() => new(
        new StubImportService(),
        new StubOutputResultsService(),
        new StubOutputValuesService());

    private sealed class StubImportService : ICsvImportService
    {
        public Task Upload(IFormFile file, CancellationToken cancellationToken) => Task.CompletedTask;
    }

    private sealed class StubOutputResultsService : IOutputResultsService
    {
        public Task<List<ResultModel>> GetResultsByFilterAsync(ResultFilter filter, CancellationToken cancellationToken) =>
            Task.FromResult(new List<ResultModel>());
    }

    private sealed class StubOutputValuesService : IOutputValuesService
    {
        public Task<List<ValueModel>> GetLastTenValuesAsync(string fileName, CancellationToken cancellationToken) =>
            Task.FromResult(new List<ValueModel>());
    }
}
