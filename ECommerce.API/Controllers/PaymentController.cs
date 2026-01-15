using ECommerce.Application.DTO.Payment;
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
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        public PaymentController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpPost("create-order")]
        public async Task<IActionResult> CreateRazorpayOrder(Guid orderId)
        {
            var result = await _paymentService.CreateRazorpayOrderAsync(orderId);
            return Ok(result);
        }

        [HttpPost("verify")]
        public async Task<IActionResult> VerifyPayment([FromBody] RazorpayVerifyDto dto)
        {
            var isValid = await _paymentService.VerifyPaymentAsync(dto);

            if (isValid)
            {
                return Ok(ApiResponse<string>.SuccessResponse(
                    null, "Payment verified successfully"
                ));
            }

            return BadRequest(ApiResponse<string>.FailureResponse(
                "Payment verification failed"
            ));


        }
    }
}
