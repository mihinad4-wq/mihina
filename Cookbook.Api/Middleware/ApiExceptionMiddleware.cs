using System.Diagnostics;
using Cookbook.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Cookbook.Api.Middleware;

public class ApiExceptionMiddleware(RequestDelegate next, ILogger<ApiExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex) when (!context.Response.HasStarted && !context.RequestAborted.IsCancellationRequested)
        {
            var (status, detail) = ex switch
            {
                InvalidRecipeException or BadHttpRequestException => (400, "Ошибки валидации."),
                EntityNotFoundException => (404, ex.Message),
                ConflictException => (409, ex.Message),
                DbUpdateConcurrencyException => (409, "Запись изменена другим запросом."),
                DbUpdateException { InnerException: SqliteException { SqliteErrorCode: 19 } }
                    => (409, "Нарушено ограничение целостности данных."),
                SqliteException or DbUpdateException => (500, "Ошибка при обращении к базе данных."),
                _ => (500, "Не удалось выполнить запрос.")
            };
            if (status == 500)
                logger.LogError(ex, "Ошибка обработки {Path}", context.Request.Path);

            context.Response.Clear();
            if (ex is InvalidRecipeException invalid)
            {
                await Results.ValidationProblem(invalid.Errors, detail: detail, title: "Bad Request",
                    instance: context.Request.Path).ExecuteAsync(context);
                return;
            }

            await Results.Problem(statusCode: status, title: ReasonPhrases.GetReasonPhrase(status),
                detail: detail, instance: context.Request.Path,
                extensions: new Dictionary<string, object?>
                {
                    ["traceId"] = Activity.Current?.Id ?? context.TraceIdentifier
                }).ExecuteAsync(context);
        }
    }

    public static IActionResult ValidationError(ActionContext context) =>
        new BadRequestObjectResult(new ValidationProblemDetails(context.ModelState)
        {
            Status = 400,
            Title = "Bad Request",
            Detail = "Ошибки валидации.",
            Instance = context.HttpContext.Request.Path,
            Extensions = { ["traceId"] = Activity.Current?.Id ?? context.HttpContext.TraceIdentifier }
        }) { ContentTypes = { "application/problem+json" } };
}
