using System.Diagnostics;

namespace VideoGamesAPI.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var requestId = context.TraceIdentifier;

        LogRequestStart(context, requestId);

        var originalBodyStream = context.Response.Body;

        try
        {
            await _next(context);

            stopwatch.Stop();
            LogRequestEnd(context, requestId, stopwatch.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            LogRequestError(context, requestId, stopwatch.ElapsedMilliseconds, ex);
            throw;
        }
        finally
        {
            context.Response.Body = originalBodyStream;
        }
    }

    private void LogRequestStart(HttpContext context, string requestId)
    {
        var request = context.Request;
        
        _logger.LogInformation(
            "HTTP {Method} {Path} started | RequestId: {RequestId} | RemoteIP: {RemoteIP} | UserAgent: {UserAgent}",
            request.Method,
            request.Path,
            requestId,
            context.Connection.RemoteIpAddress?.ToString() ?? "Unknown",
            request.Headers.UserAgent.ToString()
        );
    }

    private void LogRequestEnd(HttpContext context, string requestId, long elapsedMilliseconds)
    {
        var request = context.Request;
        var response = context.Response;

        var logLevel = response.StatusCode >= 400 ? LogLevel.Warning : LogLevel.Information;

        _logger.Log(
            logLevel,
            "HTTP {Method} {Path} completed | RequestId: {RequestId} | StatusCode: {StatusCode} | Duration: {Duration}ms",
            request.Method,
            request.Path,
            requestId,
            response.StatusCode,
            elapsedMilliseconds
        );
    }

    private void LogRequestError(HttpContext context, string requestId, long elapsedMilliseconds, Exception ex)
    {
        var request = context.Request;

        _logger.LogError(
            ex,
            "HTTP {Method} {Path} failed | RequestId: {RequestId} | Duration: {Duration}ms | Error: {ErrorMessage}",
            request.Method,
            request.Path,
            requestId,
            elapsedMilliseconds,
            ex.Message
        );
    }
}
