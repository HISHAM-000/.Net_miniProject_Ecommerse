using ECommerce.Application.DTO.Payment;
using ECommerce.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Interface
{
    public interface IPaymentService
    {
        Task<RazorpayOrderResponseDto> CreateRazorpayOrderAsync(Guid orderId);
        Task<bool> VerifyPaymentAsync(RazorpayVerifyDto dto);
    }
}
