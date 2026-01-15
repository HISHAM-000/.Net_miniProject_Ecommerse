using ECommerce.Application.Constants;
using ECommerce.Application.DTO.Wishlist;
using ECommerce.Application.Interface;
using ECommerce.Application.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class WishlistController : BaseController
    {
        private readonly IWishlistService _wishlistService;
        public WishlistController(IWishlistService wishlistService)
        {
            _wishlistService = wishlistService;
        }

        [HttpPost]
        public async Task<IActionResult>Add(AddToWishlistDto dto)
        {
            await _wishlistService.AddAsync(UserId,dto.ProductId);
            return Ok(ApiResponse<string>.SuccessResponse(
                null,ApiMessages.WishlistItemAdded));
        }

        [HttpDelete("{productId}")]
        public async Task<IActionResult>Remove(int productId)
        {
            await _wishlistService.RemoveAsync(UserId, productId);
            return Ok(ApiResponse<string>.SuccessResponse(
                null,ApiMessages.WishlistItemRemoved));
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var result = await _wishlistService.GetMyWishlistAsync(UserId);
            if (!result.Any())
            {
                 return Ok(ApiResponse<IEnumerable<WishlistItemResponseDto>>
                  .SuccessResponse(result, ApiMessages.WishlistEmpty));
            }
            return Ok(ApiResponse<IEnumerable<WishlistItemResponseDto>>.SuccessResponse(
                result,ApiMessages.WishlistFetched));
        }

        [HttpPost("add-to-cart/{productId}")]
        public async Task<IActionResult> AddToCart(int productId)
        {
            await _wishlistService.AddToCartAsync(UserId, productId);
            return Ok(ApiResponse<string>.SuccessResponse(
                null,ApiMessages.WishlistToCart));
        }
    }
}
