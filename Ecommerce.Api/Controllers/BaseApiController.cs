using Microsoft.AspNetCore.Mvc;
using Ecommerce.Api.Models;

namespace Ecommerce.Api.Controllers;


[ApiController]
public abstract class BaseApiController : ControllerBase
{
    
    protected ActionResult<ApiResponse<T>> SuccessResponse<T>(
        T data,
        string message = "Request successful",
        int statusCode = StatusCodes.Status200OK,
        object? metadata = null)
    {
        ApiResponse<T> response = ApiResponse<T>.SuccessResponse(data, message, statusCode, metadata);
        return StatusCode(statusCode, response);
    }

    
    protected ActionResult<ApiResponse> SuccessResponseNoData(
        string message = "Request successful",
        int statusCode = StatusCodes.Status200OK)
    {
        ApiResponse response = ApiResponse.SuccessResult(message, statusCode);
        return StatusCode(statusCode, response);
    }

   
    protected ActionResult<ApiResponse<T>> CreatedResponse<T>(
        T data,
        string message = "Resource created successfully")
    {
        return SuccessResponse(data, message, StatusCodes.Status201Created);
    }

    
    protected ActionResult<ApiResponse> AcceptedResponse(
        string message = "Request accepted for processing")
    {
        return SuccessResponseNoData(message, StatusCodes.Status202Accepted);
    }

    
    protected ActionResult NoContentResponse()
    {
        return NoContent();
    }

    
    protected ActionResult<ApiResponse<T>> PaginatedResponse<T>(
        T data,
        int currentPage,
        int pageSize,
        int totalCount,
        string message = "Request successful")
    {
        var metadata = new
        {
            currentPage,
            pageSize,
            totalCount,
            totalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
            hasNextPage = currentPage < (int)Math.Ceiling(totalCount / (double)pageSize),
            hasPreviousPage = currentPage > 1
        };

        return SuccessResponse(data, message, StatusCodes.Status200OK, metadata);
    }
}
