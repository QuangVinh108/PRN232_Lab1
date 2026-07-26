using Microsoft.AspNetCore.Mvc;
using Asp.Versioning;
using PRN232.Lab1.IdentityService.RequestModels;
using PRN232.Lab1.IdentityService.ResponseModels;
using PRN232.Lab1.IdentityService.Services;
using System.Threading.Tasks;

namespace PRN232.Lab1.IdentityService.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/auth")]
    [Route("api/v{version:apiVersion}/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _authService.LoginAsync(request.Username, request.Password);
            if (result == null)
            {
                return Unauthorized(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid username or password",
                    Errors = "401"
                });
            }

            var response = new AuthResponse
            {
                AccessToken = result.AccessToken,
                RefreshToken = result.RefreshToken,
                ExpiresIn = result.ExpiresIn
            };

            return Ok(ApiResponse<AuthResponse>.Ok(response, message: "Login successful"));
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _authService.RefreshTokenAsync(request.RefreshToken);
            if (result == null)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid or expired refresh token",
                    Errors = "400"
                });
            }

            var response = new AuthResponse
            {
                AccessToken = result.AccessToken,
                RefreshToken = result.RefreshToken,
                ExpiresIn = result.ExpiresIn
            };

            return Ok(ApiResponse<AuthResponse>.Ok(response, message: "Token refreshed successfully"));
        }
    }
}
