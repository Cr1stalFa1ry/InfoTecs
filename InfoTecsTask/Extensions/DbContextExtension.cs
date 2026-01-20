using Infrastructure.Context;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InfoTecsTask.Extensions;

public static class DbContextExtension
{
    public static IServiceCollection AddContext(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<CsvDbContext>(
            options =>
            {
                options.UseNpgsql(configuration.GetConnectionString(nameof(CsvDbContext)));
            }
        );

        services.AddScoped<ICsvDbContext, CsvDbContext>();

        return services;
    }
}

