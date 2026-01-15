using ECommerce.Application.Constants;
using ECommerce.Application.DTO.Order;
using ECommerce.Application.Interface;
using ECommerce.Application.Responses;
using ECommerce.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : BaseController
    {
        private readonly IOrderService _orderService;
        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [Authorize]
        [HttpGet("create")]
        public async Task<IActionResult> CreateOrder()
        {
            var result = await _orderService.CreateOrderAsync(UserId);
            return Ok(ApiResponse<OrderResponseDto>.SuccessResponse(
                result,ApiMessages.OrderCreated));
        }

        [Authorize]
        [HttpGet("myOrder")]
        public async Task<IActionResult> GetMyOrders()
        {
            var result = await _orderService.GetMyOrdersAsync(UserId);
            return Ok(ApiResponse<IEnumerable<OrderResponseDto>>.SuccessResponse(
                result,ApiMessages.OrdersFetched));
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("allOrders")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _orderService.GetAllOrdersAsync();
            return Ok(ApiResponse<IEnumerable<OrderResponseDto>>.SuccessResponse(
                result,ApiMessages.OrdersFetched));
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("status/{orderId}")]
        public async Task<IActionResult> UpdateStatus(Guid orderId, [FromQuery] OrderStatus status)
        {
            await _orderService.UpdateOrderStatusAsync(orderId, status);
            return Ok(ApiResponse<string>.SuccessResponse(
                null, ApiMessages.OrderStatusUpdated));
        }
    }
}
