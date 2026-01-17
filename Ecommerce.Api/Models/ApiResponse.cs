namespace Ecommerce.Api.Models;

/// <summary>
/// Standard API response wrapper for successful responses
/// </summary>
/// <typeparam name="T">Type of data being returned</typeparam>
public class ApiResponse<T>
{
    /// <summary>
    /// Indicates if the request was successful
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// HTTP status code
    /// </summary>
    public int StatusCode { get; set; }

    /// <summary>
    /// Human-readable message about the response
    /// </summary>
    public string Message { get; set; }

    /// <summary>
    /// The actual data payload
    /// </summary>
    public T? Data { get; set; }

    /// <summary>
    /// Timestamp when the response was generated
    /// </summary>
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// Optional metadata (pagination info, etc.)
    /// </summary>
    public object? Metadata { get; set; }

    public ApiResponse()
    {
        Timestamp = DateTime.UtcNow;
        Message = string.Empty;
    }

    /// <summary>
    /// Creates a successful response
    /// </summary>
    public static ApiResponse<T> SuccessResponse(T data, string message = "Request successful", int statusCode = 200, object? metadata = null)
    {
        return new ApiResponse<T>
        {
            Success = true,
            StatusCode = statusCode,
            Message = message,
            Data = data,
            Metadata = metadata
        };
    }

    /// <summary>
    /// Creates an error response
    /// </summary>
    public static ApiResponse<T> ErrorResponse(string message, int statusCode = 500, object? metadata = null)
    {
        return new ApiResponse<T>
        {
            Success = false,
            StatusCode = statusCode,
            Message = message,
            Data = default,
            Metadata = metadata
        };
    }
}

/// <summary>
/// Standard API response wrapper for responses without data payload
/// </summary>
public class ApiResponse : ApiResponse<object>
{
    /// <summary>
    /// Creates a successful response without data
    /// </summary>
    public static ApiResponse SuccessResult(string message = "Request successful", int statusCode = 200)
    {
        ApiResponse response = new ApiResponse();
        response.Success = true;
        response.StatusCode = statusCode;
        response.Message = message;
        response.Data = null;
        return response;
    }

    /// <summary>
    /// Creates an error response without data
    /// </summary>
    public static ApiResponse ErrorResult(string message, int statusCode = 500)
    {
        ApiResponse response = new ApiResponse();
        response.Success = false;
        response.StatusCode = statusCode;
        response.Message = message;
        response.Data = null;
        return response;
    }
}
