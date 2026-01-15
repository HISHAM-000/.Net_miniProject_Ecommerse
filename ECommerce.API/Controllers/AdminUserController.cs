using ECommerce.Application.Constants;
using ECommerce.Application.DTO.User;
using ECommerce.Application.Interface;
using ECommerce.Application.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminUserController : ControllerBase
    {
        private readonly IAdminUserService _adminUserService;
        public AdminUserController(IAdminUserService adminUserService)
        {
            _adminUserService = adminUserService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var result = await _adminUserService.GetAllUsersAsync();
            return Ok(ApiResponse<IEnumerable<UserResponseDto>>.SuccessResponse(
                result, ApiMessages.UserRetrieved));
        }

        [HttpGet("{id:guid}/block")]
        public async Task<IActionResult> GetUserById(Guid id)
        {
            var user = await _adminUserService.GetUserByIdAsync(id);
            return Ok(ApiResponse<UserResponseDto>.SuccessResponse(
                user, ApiMessages.UserRetrieved));
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> BlockUser(Guid id)
        {
            await _adminUserService.BlockUserAsync(id);
            return Ok(ApiResponse<string>.SuccessResponse(
                null,ApiMessages.UserBlocked));
        }

        [HttpPut("{id:guid}/unblock")]
        public async Task<IActionResult> UnblockUser(Guid id)
        {
            await _adminUserService.UnblockUserAsync(id);
            return Ok(ApiResponse<string>.SuccessResponse(
                null, ApiMessages.UserUnblocked));
        }


    }
}
