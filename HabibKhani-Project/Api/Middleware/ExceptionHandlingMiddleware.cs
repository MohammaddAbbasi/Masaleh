using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database update error while processing {Path}", context.Request.Path);
            await WriteErrorAsync(
                context,
                StatusCodes.Status409Conflict,
                "خطا در ذخیره‌سازی اطلاعات پایگاه داده. ممکن است مقدار تکراری یا محدودیت ارتباطی وجود داشته باشد.",
                _environment.IsDevelopment() ? ex.InnerException?.Message ?? ex.Message : null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception while processing {Path}", context.Request.Path);
            await WriteErrorAsync(
                context,
                StatusCodes.Status500InternalServerError,
                "خطای غیرمنتظره‌ای در سرور رخ داد. لطفاً مجدداً تلاش کنید.",
                _environment.IsDevelopment() ? ex.Message : null);
        }
    }

    private static async Task WriteErrorAsync(HttpContext context, int statusCode, string message, string? detail)
    {
        if (context.Response.HasStarted)
        {
            return;
        }

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json; charset=utf-8";

        string payload = JsonSerializer.Serialize(new { message, detail });
        await context.Response.WriteAsync(payload);
    }
}
