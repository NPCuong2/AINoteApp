using AINoteApp.Application.Common.Exceptions;
using FluentValidation;
using System.Text.Json;

namespace AINoteApp.API.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
    { _next = next; _logger = logger; }

    public async Task InvokeAsync(HttpContext context)
    {
        try { await _next(context); }
        catch (Exception ex) { await HandleAsync(context, ex); }
    }

    private async Task HandleAsync(HttpContext ctx, Exception ex)
    {
        if (ex is ValidationException or UnauthorizedAccessException or ForbiddenAccessException or NotFoundException or ConflictException)
            _logger.LogWarning(ex, "Handled exception");
        else
            _logger.LogError(ex, "Unhandled exception");

        var (status, message) = ex switch
        {
            ValidationException e => (StatusCodes.Status400BadRequest, string.Join("; ",
                e.Errors.Select(e => e.ErrorMessage))),
            UnauthorizedAccessException e => (StatusCodes.Status401Unauthorized, e.Message),
            ForbiddenAccessException e => (StatusCodes.Status403Forbidden, e.Message),
            NotFoundException e => (404, e.Message),
            ConflictException e => (StatusCodes.Status409Conflict, e.Message),
            InvalidOperationException e when e.Message.Contains("Email", StringComparison.OrdinalIgnoreCase)
                || e.Message.Contains("duplicate", StringComparison.OrdinalIgnoreCase)
                || e.Message.Contains("already", StringComparison.OrdinalIgnoreCase)
                || e.Message.Contains("tồn tại", StringComparison.OrdinalIgnoreCase)
                => (StatusCodes.Status409Conflict, e.Message),
            _ => (StatusCodes.Status500InternalServerError, "Lỗi hệ thống, vui lòng thử lại.")
        };
        ctx.Response.StatusCode = status;
        ctx.Response.ContentType = "application/json";
        await ctx.Response.WriteAsync(JsonSerializer.Serialize(
            new { status, message }));
    }
}
