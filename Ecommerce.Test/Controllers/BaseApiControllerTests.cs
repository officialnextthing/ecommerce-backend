using Ecommerce.Api.Controllers;
using Ecommerce.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Test.Controllers;

public class BaseApiControllerTests
{
    private class TestController : BaseApiController
    {
        public ActionResult<ApiResponse<string>> TestSuccessResponse(string data)
        {
            return SuccessResponse(data);
        }

        public ActionResult<ApiResponse> TestSuccessResponseNoData()
        {
            return SuccessResponseNoData();
        }

        public ActionResult<ApiResponse<string>> TestCreatedResponse(string data)
        {
            return CreatedResponse(data);
        }

        public ActionResult<ApiResponse> TestAcceptedResponse()
        {
            return AcceptedResponse();
        }

        public ActionResult TestNoContentResponse()
        {
            return NoContentResponse();
        }

        public ActionResult<ApiResponse<List<string>>> TestPaginatedResponse(
            List<string> data,
            int currentPage,
            int pageSize,
            int totalCount)
        {
            return PaginatedResponse(data, currentPage, pageSize, totalCount);
        }
    }

    private readonly TestController _controller;

    public BaseApiControllerTests()
    {
        _controller = new TestController();
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
    }

    [Fact]
    public void SuccessResponse_ReturnsCorrectStatusCodeAndData()
    {
        // Arrange
        string testData = "test data";

        // Act
        ActionResult<ApiResponse<string>> result = _controller.TestSuccessResponse(testData);

        // Assert
        ObjectResult? objectResult = result.Result as ObjectResult;
        Assert.NotNull(objectResult);
        Assert.Equal(StatusCodes.Status200OK, objectResult.StatusCode);

        ApiResponse<string>? response = objectResult.Value as ApiResponse<string>;
        Assert.NotNull(response);
        Assert.True(response.Success);
        Assert.Equal(testData, response.Data);
    }

    [Fact]
    public void SuccessResponseNoData_ReturnsCorrectStatusCode()
    {
        // Act
        ActionResult<ApiResponse> result = _controller.TestSuccessResponseNoData();

        // Assert
        ObjectResult? objectResult = result.Result as ObjectResult;
        Assert.NotNull(objectResult);
        Assert.Equal(StatusCodes.Status200OK, objectResult.StatusCode);

        ApiResponse? response = objectResult.Value as ApiResponse;
        Assert.NotNull(response);
        Assert.True(response.Success);
        Assert.Null(response.Data);
    }

    [Fact]
    public void CreatedResponse_Returns201StatusCode()
    {
        // Arrange
        string testData = "created data";

        // Act
        ActionResult<ApiResponse<string>> result = _controller.TestCreatedResponse(testData);

        // Assert
        ObjectResult? objectResult = result.Result as ObjectResult;
        Assert.NotNull(objectResult);
        Assert.Equal(StatusCodes.Status201Created, objectResult.StatusCode);
    }

    [Fact]
    public void AcceptedResponse_Returns202StatusCode()
    {
        // Act
        ActionResult<ApiResponse> result = _controller.TestAcceptedResponse();

        // Assert
        ObjectResult? objectResult = result.Result as ObjectResult;
        Assert.NotNull(objectResult);
        Assert.Equal(StatusCodes.Status202Accepted, objectResult.StatusCode);
    }

    [Fact]
    public void NoContentResponse_Returns204StatusCode()
    {
        // Act
        ActionResult result = _controller.TestNoContentResponse();

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public void PaginatedResponse_IncludesCorrectMetadata()
    {
        // Arrange
        List<string> testData = new List<string> { "item1", "item2", "item3" };
        int currentPage = 1;
        int pageSize = 10;
        int totalCount = 25;

        // Act
        ActionResult<ApiResponse<List<string>>> result = _controller.TestPaginatedResponse(
            testData, currentPage, pageSize, totalCount);

        // Assert
        ObjectResult? objectResult = result.Result as ObjectResult;
        Assert.NotNull(objectResult);
        Assert.Equal(StatusCodes.Status200OK, objectResult.StatusCode);

        ApiResponse<List<string>>? response = objectResult.Value as ApiResponse<List<string>>;
        Assert.NotNull(response);
        Assert.NotNull(response.Metadata);
    }
}
