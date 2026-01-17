namespace Ecommerce.Api.Exceptions;

/// <summary>
/// Base exception class for all custom application exceptions
/// </summary>
public abstract class AppException : Exception
{
    /// <summary>
    /// HTTP status code associated with this exception
    /// </summary>
    public int StatusCode { get; }

    /// <summary>
    /// Specific error code for client-side handling
    /// </summary>
    public string ErrorCode { get; }

    protected AppException(string message, int statusCode, string errorCode)
        : base(message)
    {
        StatusCode = statusCode;
        ErrorCode = errorCode;
    }

    protected AppException(string message, Exception innerException, int statusCode, string errorCode)
        : base(message, innerException)
    {
        StatusCode = statusCode;
        ErrorCode = errorCode;
    }
}

/// <summary>
/// Exception for resource not found scenarios (404)
/// </summary>
public class NotFoundException : AppException
{
    public NotFoundException(string message)
        : base(message, StatusCodes.Status404NotFound, "NOT_FOUND")
    {
    }

    public NotFoundException(string resourceName, object key)
        : base($"{resourceName} with key '{key}' was not found.", StatusCodes.Status404NotFound, "NOT_FOUND")
    {
    }
}

/// <summary>
/// Exception for validation errors (400)
/// </summary>
public class ValidationException : AppException
{
    public IDictionary<string, string[]> Errors { get; }

    public ValidationException(IDictionary<string, string[]> errors)
        : base("One or more validation errors occurred.", StatusCodes.Status400BadRequest, "VALIDATION_ERROR")
    {
        Errors = errors;
    }

    public ValidationException(string message)
        : base(message, StatusCodes.Status400BadRequest, "VALIDATION_ERROR")
    {
        Errors = new Dictionary<string, string[]>();
    }
}

/// <summary>
/// Exception for bad request scenarios (400)
/// </summary>
public class BadRequestException : AppException
{
    public BadRequestException(string message)
        : base(message, StatusCodes.Status400BadRequest, "BAD_REQUEST")
    {
    }

    public BadRequestException(string message, Exception innerException)
        : base(message, innerException, StatusCodes.Status400BadRequest, "BAD_REQUEST")
    {
    }
}

/// <summary>
/// Exception for unauthorized access (401)
/// </summary>
public class UnauthorizedException : AppException
{
    public UnauthorizedException(string message = "Unauthorized access.")
        : base(message, StatusCodes.Status401Unauthorized, "UNAUTHORIZED")
    {
    }
}

/// <summary>
/// Exception for forbidden access (403)
/// </summary>
public class ForbiddenException : AppException
{
    public ForbiddenException(string message = "Access to this resource is forbidden.")
        : base(message, StatusCodes.Status403Forbidden, "FORBIDDEN")
    {
    }
}

/// <summary>
/// Exception for conflict scenarios (409)
/// </summary>
public class ConflictException : AppException
{
    public ConflictException(string message)
        : base(message, StatusCodes.Status409Conflict, "CONFLICT")
    {
    }
}

/// <summary>
/// Exception for internal server errors (500)
/// </summary>
public class InternalServerException : AppException
{
    public InternalServerException(string message = "An internal server error occurred.")
        : base(message, StatusCodes.Status500InternalServerError, "INTERNAL_ERROR")
    {
    }

    public InternalServerException(string message, Exception innerException)
        : base(message, innerException, StatusCodes.Status500InternalServerError, "INTERNAL_ERROR")
    {
    }
}

/// <summary>
/// Exception for external service failures (502)
/// </summary>
public class ExternalServiceException : AppException
{
    public ExternalServiceException(string serviceName, string message)
        : base($"External service '{serviceName}' failed: {message}", StatusCodes.Status502BadGateway, "EXTERNAL_SERVICE_FAILURE")
    {
    }

    public ExternalServiceException(string serviceName, string message, Exception innerException)
        : base($"External service '{serviceName}' failed: {message}", innerException, StatusCodes.Status502BadGateway, "EXTERNAL_SERVICE_FAILURE")
    {
    }
}
