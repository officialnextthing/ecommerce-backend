using Ecommerce.Api.Models;

namespace Ecommerce.Test.Models;

public class ApiResponseTests
{
    [Fact]
    public void SuccessResponse_CreatesResponseWithCorrectProperties()
    {
        // Arrange
        string data = "test data";
        string message = "Custom message";
        int statusCode = 200;

        // Act
        ApiResponse<string> response = ApiResponse<string>.SuccessResponse(data, message, statusCode);

        // Assert
        Assert.True(response.Success);
        Assert.Equal(data, response.Data);
        Assert.Equal(message, response.Message);
        Assert.Equal(statusCode, response.StatusCode);
    }

    [Fact]
    public void ErrorResponse_CreatesResponseWithCorrectProperties()
    {
        // Arrange
        string message = "Error occurred";
        int statusCode = 500;

        // Act
        ApiResponse<string> response = ApiResponse<string>.ErrorResponse(message, statusCode);

        // Assert
        Assert.False(response.Success);
        Assert.Null(response.Data);
        Assert.Equal(message, response.Message);
        Assert.Equal(statusCode, response.StatusCode);
    }

    [Fact]
    public void ApiResponse_HasTimestamp()
    {
        // Arrange
        DateTime before = DateTime.UtcNow;

        // Act
        ApiResponse<string> response = new ApiResponse<string>();
        DateTime after = DateTime.UtcNow;

        // Assert
        Assert.InRange(response.Timestamp, before, after);
    }

    [Fact]
    public void SuccessResult_CreatesResponseWithoutData()
    {
        // Arrange
        string message = "Success";

        // Act
        ApiResponse response = ApiResponse.SuccessResult(message);

        // Assert
        Assert.True(response.Success);
        Assert.Null(response.Data);
        Assert.Equal(message, response.Message);
    }

    [Fact]
    public void ErrorResult_CreatesResponseWithoutData()
    {
        // Arrange
        string message = "Error";

        // Act
        ApiResponse response = ApiResponse.ErrorResult(message);

        // Assert
        Assert.False(response.Success);
        Assert.Null(response.Data);
        Assert.Equal(message, response.Message);
    }
}
