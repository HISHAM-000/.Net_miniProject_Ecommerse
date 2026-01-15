using ECommerce.Application.Constants;
using ECommerce.Application.DTO.Auth;
using ECommerce.Application.Interface;
using ECommerce.Application.Responses;
using ECommerce.Domain.Enums;
using ECommerce.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    [Route("api/user")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IAuthService _authService;
        public UserController(IAuthService authService)
        {
            _authService = authService;
        }
        [HttpPost("signup")]
        public async Task<IActionResult> SignUp(SignUpDto dto)
        {
            await _authService.SignUpAsync(dto);
            return Ok( ApiResponse<string>.SuccessResponse(null,ApiMessages.UserRegistered));
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
           var result = await _authService.UserLoginAsync(dto);
            return Ok(ApiResponse<LoginResponseDto>.SuccessResponse(
                result,
                ApiMessages.LoginSuccess));
        }
        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken(RefreshTokenDto dto)
        {
            var result = await _authService.RefreshTokenAsync(dto);
            return Ok(ApiResponse<LoginResponseDto>.SuccessResponse(
                result,
                ApiMessages.RefreshtokenGenerate));
        }
    }
}
