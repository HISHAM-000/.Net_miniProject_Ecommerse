using ECommerce.Application.Constants;
using ECommerce.Application.DTO.Cart;
using ECommerce.Application.Interface;
using ECommerce.Application.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CartController : BaseController
    {
        private readonly ICartService _cartService;
        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            var cart = await _cartService.GetCartAsync(UserId);
            return Ok(ApiResponse<CartResponseDto>.SuccessResponse(
                cart,ApiMessages.CartRetrieved));
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartDto dto)
        {
            await _cartService.AddToCartAsync(UserId, dto);
            return Ok(ApiResponse<string>.SuccessResponse(
                null,ApiMessages.AddedToCart));
        }

        [HttpPut("{cartItemId:int}")]
        public async Task<IActionResult> UpdateCartItem(
            int cartItemId,
            UpdateCartItemDto dto)
        {
            await _cartService.UpdateCartItemAsync(UserId, cartItemId, dto);
            return Ok(ApiResponse<string>.SuccessResponse(
                null,ApiMessages.CartItemUpdated));
        }

        [HttpDelete("{cartItemId:int}")]
        public async Task<IActionResult> RemoveCartItem(int cartItemId)
        {
            await _cartService.RemoveCartItemAsync(UserId, cartItemId);
            return Ok(ApiResponse<string>.SuccessResponse(
                null,ApiMessages.CartItemDeleted));
        }


    }
}
