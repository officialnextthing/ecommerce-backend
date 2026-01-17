namespace Ecommerce.Api.Models;

/// <summary>
/// Detailed error information for API responses
/// </summary>
public class ApiError
{
    /// <summary>
    /// Indicates if the request was successful (always false for errors)
    /// </summary>
    public bool Success { get; set; } = false;

    /// <summary>
    /// HTTP status code
    /// </summary>
    public int StatusCode { get; set; }

    /// <summary>
    /// Human-readable error message
    /// </summary>
    public string Message { get; set; }

    /// <summary>
    /// Specific error code for client-side handling
    /// </summary>
    public string? ErrorCode { get; set; }

    /// <summary>
    /// Detailed error information (for development/debugging)
    /// </summary>
    public string? Details { get; set; }

    /// <summary>
    /// Stack trace (only in development environment)
    /// </summary>
    public string? StackTrace { get; set; }

    /// <summary>
    /// Validation errors (for 400 Bad Request scenarios)
    /// </summary>
    public List<ValidationError>? ValidationErrors { get; set; }

    /// <summary>
    /// Timestamp when the error occurred
    /// </summary>
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// Request path that caused the error
    /// </summary>
    public string? Path { get; set; }

    public ApiError()
    {
        Timestamp = DateTime.UtcNow;
        Message = string.Empty;
    }

    public ApiError(int statusCode, string message, string? errorCode = null)
    {
        StatusCode = statusCode;
        Message = message;
        ErrorCode = errorCode;
        Timestamp = DateTime.UtcNow;
    }
}

/// <summary>
/// Represents a validation error
/// </summary>
public class ValidationError
{
    /// <summary>
    /// Name of the field that failed validation
    /// </summary>
    public string Field { get; set; } = string.Empty;

    /// <summary>
    /// Validation error message
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// The value that failed validation
    /// </summary>
    public object? AttemptedValue { get; set; }
}
