using ECommerce.Application.Constants;
using ECommerce.Application.DTO.Auth;
using ECommerce.Application.Interface;
using ECommerce.Application.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    [Route("api/admin")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AdminController(IAuthService authService)
        {
            _authService = authService;
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
           var result = await _authService.AdminLoginAsync(dto);
            return Ok(ApiResponse<LoginResponseDto>.SuccessResponse(
                result,ApiMessages.LoginSuccess));
        }
    }
}
