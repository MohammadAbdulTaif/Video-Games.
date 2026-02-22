using System.Diagnostics;

namespace VideoGamesGateway.Middleware;

public class GatewayLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GatewayLoggingMiddleware> _logger;

    public GatewayLoggingMiddleware(RequestDelegate next, ILogger<GatewayLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var requestId = context.TraceIdentifier;

        _logger.LogInformation(
            "[Gateway] Incoming request: {Method} {Path} | RequestId: {RequestId} | RemoteIP: {RemoteIP}",
            context.Request.Method,
            context.Request.Path,
            requestId,
            context.Connection.RemoteIpAddress?.ToString() ?? "Unknown"
        );

        try
        {
            await _next(context);

            stopwatch.Stop();

            var logLevel = context.Response.StatusCode >= 400 ? LogLevel.Warning : LogLevel.Information;

            _logger.Log(
                logLevel,
                "[Gateway] Request completed: {Method} {Path} | RequestId: {RequestId} | StatusCode: {StatusCode} | Duration: {Duration}ms",
                context.Request.Method,
                context.Request.Path,
                requestId,
                context.Response.StatusCode,
                stopwatch.ElapsedMilliseconds
            );
        }
        catch (Exception ex)
        {
            stopwatch.Stop();

            _logger.LogError(
                ex,
                "[Gateway] Request failed: {Method} {Path} | RequestId: {RequestId} | Duration: {Duration}ms",
                context.Request.Method,
                context.Request.Path,
                requestId,
                stopwatch.ElapsedMilliseconds
            );

            throw;
        }
    }
}

public static class GatewayLoggingMiddlewareExtensions
{
    public static IApplicationBuilder UseGatewayLogging(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<GatewayLoggingMiddleware>();
    }
}
