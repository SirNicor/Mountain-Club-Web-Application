#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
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
        catch (OperationCanceledException ex)
        {
            _logger.LogInformation(ex, "Request cancelled: {Path}", context.Request.Path);
        }
        catch (Exception ex)
        {
            if (context.Response.HasStarted)
                throw;

            var (status, title, errors) = Map(ex);

            if (status == StatusCodes.Status500InternalServerError)
                _logger.LogError(ex, "Unhandled exception: {Path}", context.Request.Path);
            else
                _logger.LogWarning(ex, "Handled exception ({Status}): {Path}", status, context.Request.Path);

            var problem = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = status == StatusCodes.Status500InternalServerError
                    ? "An internal server error occurred."
                    : ex.Message,
                Instance = context.Request.Path
            };

            if (errors is not null)
                problem.Extensions["errors"] = errors;

            context.Response.StatusCode = status;
            context.Response.ContentType = "application/problem+json";
            await context.Response.WriteAsJsonAsync(problem);
        }
    }

    private (int Status, string Title, Dictionary<string, string[]>? Errors) Map(Exception ex) =>
        ex switch
        {
            NotFoundException => (StatusCodes.Status404NotFound, "Not Found", null),
            DuplicateException => (StatusCodes.Status409Conflict, "Conflict", null),
            ConcurrencyException => (StatusCodes.Status409Conflict, "Conflict", null),
            PermissionDeniedException => (StatusCodes.Status403Forbidden, "Forbidden", null),
            BusinessException => (StatusCodes.Status422UnprocessableEntity, "Business rule violation", null),
            ValidationException validationException => (
                StatusCodes.Status400BadRequest,
                "Validation failed",
                validationException.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray())),
            _ => (StatusCodes.Status500InternalServerError, "Internal Server Error", null)
        };
}