using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Student.DTOs.Request;
using Student.Services;

namespace Student.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmailOtpController : BaseController
    {
        private readonly EmailOtpService _emailOtpService;
        public EmailOtpController(EmailOtpService emailOtpService)
        {
            _emailOtpService = emailOtpService;
        }
        [HttpPost("send")]
        public async Task<IActionResult> SendOtp(
             [FromBody] SendOtpRequestDTO request)
        {
            try
            {
                await _emailOtpService.SendOtpAsync(request.Email);

                return Success(new
                {
                    success = true,
                    message = "If the request was accepted, an OTP has been sent."
                }, "OTP sent successfully." );
            }
            catch (Exception)
            {
                // Log the exception server-side; don't expose SMTP secrets.
                return StatusCode(StatusCodes.Status503ServiceUnavailable,
                    Student.DTOs.Response.ApiResponse<object>.FailureResponse(
                        "Failed to send OTP.", new List<string> { "Unable to send OTP right now." }));
            }
        }

        [HttpPost("verify")]
        public IActionResult VerifyOtp(
            [FromBody] VerifyOtpRequestDTO request)
        {
            bool verified = _emailOtpService.VerifyOtp(
                request.Email, request.Otp);

            if (!verified)
            {
                return BadRequest(Student.DTOs.Response.ApiResponse<object>.FailureResponse(
                    "Failed to verify OTP.", new List<string> { "Invalid or expired OTP." }));
            }

            return Success(new
            {
                success = true,
                message = "Email verified successfully."
            });
        }
    }
}
