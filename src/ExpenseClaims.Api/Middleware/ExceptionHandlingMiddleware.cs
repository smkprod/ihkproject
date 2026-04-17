using System.Net;
using System.Text.Json;
using ExpenseClaims.Application.Exceptions;

namespace ExpenseClaims.Api.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (AppException exception)
        {
            context.Response.StatusCode = exception.StatusCode;
            context.Response.ContentType = "application/json";

            var payload = JsonSerializer.Serialize(new { message = exception.Message });
            await context.Response.WriteAsync(payload);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Unbehandelte Ausnahme waehrend der Anfrageverarbeitung.");

            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";
            var payload = JsonSerializer.Serialize(new { message = "Es ist ein unerwarteter Serverfehler aufgetreten." });
            await context.Response.WriteAsync(payload);
        }
    }
}