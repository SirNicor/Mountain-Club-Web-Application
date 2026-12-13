using System;
using System.Threading.Tasks;
using Domain.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Api.Middleware;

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
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, message) = exception switch
        {
            NotFoundException nf => (StatusCodes.Status404NotFound, nf.Message),
            DuplicateException dp => (StatusCodes.Status409Conflict, dp.Message),
            ConcurrencyException cc => (StatusCodes.Status409Conflict, cc.Message),
            PermissionDeniedException pd => (StatusCodes.Status403Forbidden, pd.Message),
            BusinessException bex => (StatusCodes.Status400BadRequest, bex.Message),
            _ => (StatusCodes.Status500InternalServerError, "Внутренняя ошибка сервера.")
        };

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new { error = message });
    }
}
