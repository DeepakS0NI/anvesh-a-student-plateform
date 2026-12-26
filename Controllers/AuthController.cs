using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Student.DTOs.Request;
using Student.DTOs.Response;
using Student.Services.Interface;

namespace Student.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : BaseController
    {
        private readonly IAuthService authService;

        public AuthController(IAuthService authService)
        {
            this.authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] Student.DTOs.Request.StudentRegistrationDTO request)
        {
            var user = await authService.RegisterAsync(request);
            if (user is null)
            {
                return Conflict(ApiResponse<object>.FailureResponse(
                    "Registration failed.",
                    new List<string> { "Email already exists or OTP verification failed." }));
            }
            return Success(new
            {
                success = true,
                message = "User registered successfully.",
            }, "User registered successfully.");
        }

        [HttpPost("login")]
        [EnableRateLimiting("LoginLimit")]
        public async Task<IActionResult> Login([FromBody] StudentLoginDTO request)
        {
            var tokenResponse = await authService.LoginAsync(request);
            if (tokenResponse is null)
            {
                return Unauthorized(ApiResponse<object>.FailureResponse(
                    "Login failed.", new List<string> { "Invalid email or password." }));
            }

            SetAuthCookies(tokenResponse);
            return Success(new { message = "User logged in successfully." }, "User logged in successfully.");
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken()
        {
            var refreshToken = Request.Cookies["refresh_token"];

            var tokenResponse = await authService.ResponseTokenAsync(refreshToken);

            if (tokenResponse is null)
            {
                Response.Cookies.Delete("access_token", CookieOptionsForAuth());
                Response.Cookies.Delete("refresh_token", CookieOptionsForAuth());

                return Unauthorized(ApiResponse<object>.FailureResponse(
                    "Token refresh failed.", new List<string> { "Invalid or expired refresh token." }));
            }

            SetAuthCookies(tokenResponse);

            return Success(new { message = "Token refreshed successfully." }, "Token refreshed successfully.");
        }


        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            var refreshToken = Request.Cookies["refresh_token"];

            if (!string.IsNullOrWhiteSpace(refreshToken))
            {
                await authService.RevokeRefreshTokenAsync(refreshToken);
            }

            Response.Cookies.Delete("access_token", CookieOptionsForAuth());
            Response.Cookies.Delete("refresh_token", CookieOptionsForAuth());

            return Success(new { message = "Logged out successfully." }, "Logged out successfully.");
        }

        [HttpGet("test")]
        [Authorize]
        public ActionResult<string> Test()
        {
            return Ok("Test successful.");
        }



        private void SetAuthCookies(TokenResponseDTO token)
        {
            Response.Cookies.Append("access_token", token.AccessToken,
                new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.None,
                    Path = "/",
                    Expires = DateTimeOffset.UtcNow.AddHours(1)
                });

            Response.Cookies.Append("refresh_token", token.RefreshToken,
                new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.None,
                    Path = "/",
                    Expires = DateTimeOffset.UtcNow.AddDays(7)
                });
        }

        private static CookieOptions CookieOptionsForAuth()
        {
            return new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Path = "/"
            };
        }
    }
}
