using Serilog.Context;
using System.Diagnostics;

namespace Ecommerce.Api.Middleware;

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
        // Generate a unique correlation ID for this request
        string correlationId = context.TraceIdentifier ?? Guid.NewGuid().ToString();

        // Add correlation ID to response headers
        context.Response.Headers.TryAdd("X-Correlation-Id", correlationId);

        // Create a stopwatch to measure request duration
        Stopwatch stopwatch = Stopwatch.StartNew();

        // Extract request metadata
        string requestMethod = context.Request.Method;
        string requestPath = context.Request.Path;
        string requestQueryString = context.Request.QueryString.ToString();
        string userAgent = context.Request.Headers.UserAgent.ToString();
        string remoteIp = context.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
        string userId = context.User?.Identity?.Name ?? "Anonymous";

        // Enrich logs with request metadata using LogContext
        using (LogContext.PushProperty("CorrelationId", correlationId))
        using (LogContext.PushProperty("RequestMethod", requestMethod))
        using (LogContext.PushProperty("RequestPath", requestPath))
        using (LogContext.PushProperty("RequestQueryString", requestQueryString))
        using (LogContext.PushProperty("UserAgent", userAgent))
        using (LogContext.PushProperty("RemoteIp", remoteIp))
        using (LogContext.PushProperty("UserId", userId))
        {
            // Log the beginning of the request with structured data
            _logger.LogInformation(
                "HTTP Request Started: {RequestMethod} {RequestPath}{RequestQueryString} from {RemoteIp}",
                requestMethod, requestPath, requestQueryString, remoteIp);

            try
            {
                // Call the next middleware in the pipeline
                await _next(context);

                stopwatch.Stop();

                // Add ResponseTime to LogContext
                using (LogContext.PushProperty("ResponseTime", stopwatch.ElapsedMilliseconds))
                {
                    // Log the end of the request with response details
                    _logger.LogInformation(
                        "HTTP Request Completed: {RequestMethod} {RequestPath} responded {StatusCode} in {ElapsedMilliseconds} ms",
                        requestMethod,
                        requestPath,
                        context.Response.StatusCode,
                        stopwatch.ElapsedMilliseconds);
                }
            }
            catch (Exception ex)
            {
                stopwatch.Stop();

                // Add ResponseTime to LogContext
                using (LogContext.PushProperty("ResponseTime", stopwatch.ElapsedMilliseconds))
                {
                    // Log request failure with exception details
                    _logger.LogError(ex,
                        "HTTP Request Failed: {RequestMethod} {RequestPath} failed after {ElapsedMilliseconds} ms",
                        requestMethod,
                        requestPath,
                        stopwatch.ElapsedMilliseconds);
                }

                throw; // Re-throw to let other middleware handle it
            }
        }
    }
}
