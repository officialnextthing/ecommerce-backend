using Ecommerce.Api.Exceptions;

namespace Ecommerce.Test.Exceptions;

public class AppExceptionTests
{
    [Fact]
    public void NotFoundException_HasCorrectStatusCodeAndErrorCode()
    {
        // Arrange & Act
        NotFoundException exception = new NotFoundException("Resource not found");

        // Assert
        Assert.Equal(404, exception.StatusCode);
        Assert.Equal("NOT_FOUND", exception.ErrorCode);
        Assert.Equal("Resource not found", exception.Message);
    }

    [Fact]
    public void NotFoundException_WithResourceAndKey_FormatsMessageCorrectly()
    {
        // Arrange & Act
        NotFoundException exception = new NotFoundException("Product", 123);

        // Assert
        Assert.Equal("Product with key '123' was not found.", exception.Message);
    }

    [Fact]
    public void ValidationException_HasCorrectStatusCodeAndErrorCode()
    {
        // Arrange
        Dictionary<string, string[]> errors = new Dictionary<string, string[]>
        {
            { "Email", new[] { "Email is required" } }
        };

        // Act
        ValidationException exception = new ValidationException(errors);

        // Assert
        Assert.Equal(400, exception.StatusCode);
        Assert.Equal("VALIDATION_ERROR", exception.ErrorCode);
        Assert.Single(exception.Errors);
    }

    [Fact]
    public void BadRequestException_HasCorrectStatusCodeAndErrorCode()
    {
        // Arrange & Act
        BadRequestException exception = new BadRequestException("Invalid request");

        // Assert
        Assert.Equal(400, exception.StatusCode);
        Assert.Equal("BAD_REQUEST", exception.ErrorCode);
    }

    [Fact]
    public void UnauthorizedException_HasCorrectStatusCodeAndErrorCode()
    {
        // Arrange & Act
        UnauthorizedException exception = new UnauthorizedException();

        // Assert
        Assert.Equal(401, exception.StatusCode);
        Assert.Equal("UNAUTHORIZED", exception.ErrorCode);
    }

    [Fact]
    public void ForbiddenException_HasCorrectStatusCodeAndErrorCode()
    {
        // Arrange & Act
        ForbiddenException exception = new ForbiddenException();

        // Assert
        Assert.Equal(403, exception.StatusCode);
        Assert.Equal("FORBIDDEN", exception.ErrorCode);
    }

    [Fact]
    public void ConflictException_HasCorrectStatusCodeAndErrorCode()
    {
        // Arrange & Act
        ConflictException exception = new ConflictException("Resource already exists");

        // Assert
        Assert.Equal(409, exception.StatusCode);
        Assert.Equal("CONFLICT", exception.ErrorCode);
    }

    [Fact]
    public void InternalServerException_HasCorrectStatusCodeAndErrorCode()
    {
        // Arrange & Act
        InternalServerException exception = new InternalServerException();

        // Assert
        Assert.Equal(500, exception.StatusCode);
        Assert.Equal("INTERNAL_ERROR", exception.ErrorCode);
    }

    [Fact]
    public void ExternalServiceException_HasCorrectStatusCodeAndErrorCode()
    {
        // Arrange & Act
        ExternalServiceException exception = new ExternalServiceException("PaymentGateway", "Connection timeout");

        // Assert
        Assert.Equal(502, exception.StatusCode);
        Assert.Equal("EXTERNAL_SERVICE_FAILURE", exception.ErrorCode);
        Assert.Contains("PaymentGateway", exception.Message);
        Assert.Contains("Connection timeout", exception.Message);
    }
}
