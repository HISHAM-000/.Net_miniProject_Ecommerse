using ECommerce.Application.DTO.Payment;
using ECommerce.Application.Exceptions;
using ECommerce.Application.Interface;
using ECommerce.Application.Responses;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;
using ECommerce.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Razorpay.Api;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Services
{
    public class PaymentService:IPaymentService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;
        public PaymentService(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        public async Task<RazorpayOrderResponseDto> CreateRazorpayOrderAsync(Guid orderId)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if(order == null)
                throw new NotFoundException("Order no found");

            var client = new RazorpayClient(_config["Razorpay:KeyId"], _config["Razorpay:KeySecret"]);

            var option = new Dictionary<string, object>
            {
                { "amount",(int)(order.TotalAmount*100) },
                { "currency","INR" },
                { "receipt",orderId.ToString() },
                { "payment_capture",1 }
            };
            Razorpay.Api.Order razorOrder = client.Order.Create(option);

            var payment = new ECommerce.Domain.Entities.Payment
            {
                Id = Guid.NewGuid(),
                OrderId = orderId,
                RazorpayOrderId = razorOrder["id"].ToString(),
                Amount = order.TotalAmount,
                Status = PaymentStatus.Pending
            };
            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            return new RazorpayOrderResponseDto
            {
                RazorpayOrderId = payment.RazorpayOrderId,
                Amount = payment.Amount,
                Key = _config["Razorpay:KeyId"]!,
                Currency = "INR"
            };
        }

        public async Task<bool> VerifyPaymentAsync(RazorpayVerifyDto dto)
        {
            var payment = await _context.Payments.FirstOrDefaultAsync(c => c.RazorpayOrderId == dto.RazorpayOrderId);
            if (payment == null)
                return false;
                

            string keySecret = _config["Razorpay:KeySecret"]!;
            string payload = dto.RazorpayOrderId + "|" + dto.RazorpayPaymentId;
            string generatedSignature;

            using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(keySecret)))
            {
                var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
                generatedSignature = BitConverter.ToString(hash).Replace("-", "").ToLower();
            }

            bool isValid = generatedSignature == dto.RazorpaySignature;

            var order = await _context.Orders.FindAsync(payment.OrderId);

            if (isValid)
            {
                payment.RazorpayPaymentId = dto.RazorpayPaymentId;
                payment.RazorpaySignature = dto.RazorpaySignature;
                payment.Status = PaymentStatus.Success;

                if (order != null)
                    order.Status = OrderStatus.Processing;
            }
            else
            {
                payment.Status = PaymentStatus.Failed;
                if (order != null)
                    order.Status = OrderStatus.PaymentFailed;
            }

            await _context.SaveChangesAsync();

            return isValid;
        }

    }
}
