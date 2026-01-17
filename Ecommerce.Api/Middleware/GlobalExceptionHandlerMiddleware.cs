using System.Net;
using System.Text.Json;
using Ecommerce.Api.Exceptions;
using Ecommerce.Api.Logging;
using Ecommerce.Api.Models;

namespace Ecommerce.Api.Middleware;

/// <summary>
/// Global exception handler middleware that catches all unhandled exceptions
/// and returns a standardized error response
/// </summary>
public class GlobalExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;
    private readonly IWebHostEnvironment _env;

    public GlobalExceptionHandlerMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionHandlerMiddleware> logger,
        IWebHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        HttpResponse response = context.Response;
        response.ContentType = "application/json";

        ApiError apiError = new ApiError
        {
            Path = context.Request.Path,
            Timestamp = DateTime.UtcNow
        };

        switch (exception)
        {
            case AppException appException:
                // Handle custom application exceptions
                response.StatusCode = appException.StatusCode;
                apiError.StatusCode = appException.StatusCode;
                apiError.Message = appException.Message;
                apiError.ErrorCode = appException.ErrorCode;

                // Handle validation exceptions specially
                if (appException is ValidationException validationException && validationException.Errors.Any())
                {
                    apiError.ValidationErrors = validationException.Errors
                        .SelectMany(e => e.Value.Select(v => new ValidationError
                        {
                            Field = e.Key,
                            Message = v
                        }))
                        .ToList();
                }

                // Log based on severity
                if (appException.StatusCode >= 500)
                {
                    _logger.LogError(
                        exception,
                        "Application error occurred: {ErrorCode} - {Message} at {Path}",
                        appException.ErrorCode,
                        appException.Message,
                        context.Request.Path);
                }
                else
                {
                    _logger.LogWarning(
                        "Client error: {ErrorCode} - {Message} at {Path}",
                        appException.ErrorCode,
                        appException.Message,
                        context.Request.Path);
                }
                break;

            case UnauthorizedAccessException:
                // Handle .NET built-in unauthorized exception
                response.StatusCode = StatusCodes.Status401Unauthorized;
                apiError.StatusCode = StatusCodes.Status401Unauthorized;
                apiError.Message = "Unauthorized access.";
                apiError.ErrorCode = "UNAUTHORIZED";

                _logger.LogWarning(
                    "Unauthorized access attempt at {Path}",
                    context.Request.Path);
                break;

            case ArgumentException argException:
                // Handle argument exceptions as bad requests
                response.StatusCode = StatusCodes.Status400BadRequest;
                apiError.StatusCode = StatusCodes.Status400BadRequest;
                apiError.Message = argException.Message;
                apiError.ErrorCode = "BAD_REQUEST";

                _logger.LogWarning(
                    "Invalid argument: {Message} at {Path}",
                    argException.Message,
                    context.Request.Path);
                break;

            default:
                // Handle all other exceptions as internal server errors
                response.StatusCode = StatusCodes.Status500InternalServerError;
                apiError.StatusCode = StatusCodes.Status500InternalServerError;
                apiError.Message = "An unexpected error occurred.";
                apiError.ErrorCode = "INTERNAL_ERROR";

                _logger.LogError(
                    exception,
                    "Unhandled exception at {Path}: {Message}",
                    context.Request.Path,
                    exception.Message);
                break;
        }

        // Include stack trace only in development
        if (_env.IsDevelopment())
        {
            apiError.Details = exception.Message;
            apiError.StackTrace = exception.StackTrace;
        }

        JsonSerializerOptions jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        };

        string result = JsonSerializer.Serialize(apiError, jsonOptions);
        await response.WriteAsync(result);
    }
}
