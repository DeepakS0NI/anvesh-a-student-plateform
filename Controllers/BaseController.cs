using Microsoft.AspNetCore.Mvc;
using Student.DTOs.Response;

namespace Student.Controllers
{
    [ApiController]
    public class BaseController : ControllerBase
    {
        protected IActionResult Success<T>(T data, string message = "Request successful.")
        {
            return Ok(ApiResponse<T>.SuccessResponse(data, message));
        }

        protected IActionResult Created<T>(T data, string message = "created successfully.")
        {
            return StatusCode(201, ApiResponse<T>.SuccessResponse(data, message));
        }

        protected IActionResult BadRequestResponse<T>(int v, string message, List<string>? error = null)
        {
            return BadRequest( ApiResponse<T>.FailureResponse(message, error));
        }

        protected IActionResult NotFoundResponse<T>(
            string message, List<string> list)
        {
            return NotFound(ApiResponse<T>.FailureResponse(message, list));
        }
    }
}
