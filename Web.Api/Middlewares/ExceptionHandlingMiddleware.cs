using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Web.Api.Middlewares;

public class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            var traceId = Activity.Current?.Id ?? context.TraceIdentifier;
            logger.LogError(ex, "Unhandled exception (TraceId: {TraceId}) - {Message}", traceId, ex.Message);

            if (context.Response.HasStarted)
            {
                // Нельзя перезаписать ответ — логируем и пробрасываем дальше.
                logger.LogWarning("Response has already started. TraceId: {TraceId}", traceId);
                throw;
            }

            context.Response.Clear();

            var statusCode = ex switch
            {
                KeyNotFoundException => StatusCodes.Status404NotFound,
                CsvParsingException or ValidationException => StatusCodes.Status400BadRequest,
                _ => StatusCodes.Status500InternalServerError
            };

            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/problem+json";

            var problem = new ProblemDetails
            {
                Type = $"https://httpstatuses.io/{statusCode}",
                Title = statusCode == StatusCodes.Status500InternalServerError
                    ? "Внутренняя ошибка сервера."
                    : ex.Message,
                Status = statusCode,
                Instance = context.Request.Path
            };

            // Добавим traceId в extensions (полезно для корреляции)
            problem.Extensions["traceId"] = traceId;

            await context.Response.WriteAsJsonAsync(problem);
        }
    }
}

public static class ExceptionHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseCustomExceptionHandler(this IApplicationBuilder app)
    {
        return app.UseMiddleware<ExceptionHandlingMiddleware>();
    }
}
