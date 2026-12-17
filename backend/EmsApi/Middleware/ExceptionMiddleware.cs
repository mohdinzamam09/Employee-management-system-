using EmsApi.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmsApi.Middleware;

/// <summary>Global exception handling: turns exceptions into consistent ProblemDetails responses.</summary>
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _log;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> log)
    {
        _next = next;
        _log = log;
    }

    public async Task InvokeAsync(HttpContext ctx)
    {
        try
        {
            await _next(ctx);
        }
        catch (Exception ex)
        {
            var (status, title, detail) = ex switch
            {
                NotFoundException => (404, "Not found", ex.Message),
                ConflictException => (409, "Conflict", ex.Message),
                DbUpdateConcurrencyException => (409, "Conflict", "This record was changed by someone else. Reload and try again."),
                UnauthorizedException => (401, "Unauthorized", ex.Message),
                ValidationException ve => (400, "Validation failed", string.Join("; ", ve.Errors.Select(e => e.ErrorMessage))),
                _ => (500, "Server error", "An unexpected error occurred.")
            };

            if (status >= 500) _log.LogError(ex, "Unhandled exception");
            else _log.LogWarning("Request failed: {Title} - {Detail}", title, detail);

            ctx.Response.StatusCode = status;
            await ctx.Response.WriteAsJsonAsync(new ProblemDetails { Status = status, Title = title, Detail = detail });
        }
    }
}
