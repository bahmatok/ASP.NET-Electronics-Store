using Microsoft.AspNetCore.Http;
using Serilog;

namespace WEB_353503_BAHMAT.UI.Middleware;

public class ErrorLoggingMiddleware
{
    private readonly RequestDelegate _next;

    public ErrorLoggingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        await _next(context);

        // Проверяем код состояния ответа
        var statusCode = context.Response.StatusCode;
        
        // Логируем только если код состояния не начинается с 2 (не 2XX)
        if (statusCode < 200 || statusCode >= 300)
        {
            var path = context.Request.Path.Value ?? string.Empty;
            Log.Information("---> request {Path} returns {StatusCode}", path, statusCode);
        }
    }
}

