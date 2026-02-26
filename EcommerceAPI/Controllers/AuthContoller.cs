using EcommerceBAL.Responses;
using EcommerceDAL.DTO.Requests;
using EcommerceDAL.DTO.Responses;
using EcommerceDAL.Services.Auth;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceAPI.Controllers
{
    [ApiController]
    [Route("Auth")]
    public class AuthContoller : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthContoller(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost]
        [Route("login")]
        public async Task<ActionResult<BaseResponse<LoginResponse>>> Login(LoginRequest loginRequest)
        {
            var loginResponse = await _authService.LoginAsync(loginRequest);
            if (loginResponse == null)
            {
                return Unauthorized(BaseResponse<LoginResponse>.Failure("Invalid username or password"));
            }
            return Ok(BaseResponse<LoginResponse>.Success(loginResponse, "Login successful"));
        }

        [HttpPost]
        [Route("refresh-token")]
        public async Task<ActionResult<BaseResponse<LoginResponse>>> RefreshToken(RefreshTokenRequest refreshTokenRequest)
        {
            var loginResponse = await _authService.RefreshTokenAsync(refreshTokenRequest.RefreshToken);
            if (loginResponse == null)
            {
                return Unauthorized(BaseResponse<LoginResponse>.Failure("Invalid refresh token"));
            }
            return Ok(BaseResponse<LoginResponse>.Success(loginResponse, "Token refreshed successfully"));
        }

        [HttpPost]
        [Route("logout")]
        public async Task<ActionResult<BaseResponse<string>>> Logout(RefreshTokenRequest refreshTokenRequest)
        {
            var result = await _authService.LogoutAsync(refreshTokenRequest.RefreshToken);
            if (!result)
            {
                return BadRequest(BaseResponse<string>.Failure("Invalid refresh token"));
            }
            return Ok(BaseResponse<string>.Success("Logged out successfully"));
        }
    }
}
