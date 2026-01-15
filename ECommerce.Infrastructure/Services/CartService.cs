using ECommerce.Application.DTO.Cart;
using ECommerce.Application.Exceptions;
using ECommerce.Application.Interface;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Services
{
    public class CartService:ICartService
    {
        private readonly AppDbContext _context;
        public CartService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<CartResponseDto> GetCartAsync(Guid userId)
        {
            var cart = await GetorCreateCart(userId);

            var items = cart.CartItems
                .Where(ci => !ci.Product.IsDeleted) // hide deleted products
                .Select(ci => new CartItemResponseDto
                {
                    CartItemId = ci.Id,
                    ProductId = ci.ProductId,
                    ProductName = ci.Product.Name,
                    UnitPrice = ci.UnitPrice,
                    Quantity = ci.Quantity,
                    TotalPrice = ci.UnitPrice * ci.Quantity
                })
                .ToList();

            return new CartResponseDto
            {
                CartId = cart.Id,
                Items = items,
                GrandTotal = items.Sum(x => x.TotalPrice)
            };
        }

        public async Task AddToCartAsync(Guid userId, AddToCartDto dto)
        {
            var cart = await GetorCreateCart(userId);

            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == dto.ProductId && !p.IsDeleted);

            if (product == null)
                throw new NotFoundException("Product not found");

            if (product.Stock <= 0)
                throw new BadRequestException("Product is out of stock");

            if (dto.Quantity <= 0)
                throw new BadRequestException("Quantity must be greater than zero");

          
            var cartItem = await _context.CartItems
                .FirstOrDefaultAsync(c => c.CartId == cart.Id && c.ProductId == dto.ProductId);

            if (cartItem != null)
            {
                var newQuantity = cartItem.Quantity + dto.Quantity;

                if (newQuantity > product.Stock)
                    throw new BadRequestException("Insufficient stock");

                cartItem.Quantity = newQuantity;
            }
            else
            {
                if (dto.Quantity > product.Stock)
                    throw new BadRequestException("Insufficient stock");

                cartItem = new CartItem
                {
                    CartId = cart.Id,
                    ProductId = product.Id,
                    Quantity = dto.Quantity,
                    UnitPrice = product.Price
                };

                cart.CartItems.Add(cartItem);
            }

            cart.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
        public async Task UpdateCartItemAsync(Guid userId, int cartItemId, UpdateCartItemDto dto)
        {
            var cartItem = await _context.CartItems
                .Include(c => c.Cart)
                .Include(c => c.Product)
                .FirstOrDefaultAsync(c => c.Id == cartItemId);

            if (cartItem == null)
                throw new NotFoundException("Cart item not found");

            if (cartItem.Cart.UserId != userId)
                throw new UnauthorizedException("Access denied");

            if (dto.Quantity <= 0)
                throw new BadRequestException("Quantity must be greater than zero");

            if (cartItem.Product.IsDeleted)
                throw new BadRequestException("Product no longer available");

            if (dto.Quantity > cartItem.Product.Stock)
                throw new BadRequestException("Insufficient stock");

            cartItem.Quantity = dto.Quantity;
            cartItem.Cart.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }

        public async Task RemoveCartItemAsync(Guid userId, int cartItemId)
        {
            var cartItem = await _context.CartItems
                .Include(c => c.Cart)
                .FirstOrDefaultAsync(c => c.Id == cartItemId);

            if (cartItem == null)
                throw new NotFoundException("Cart item not found");

            if (cartItem.Cart.UserId != userId)
                throw new UnauthorizedException("Access denied");

            _context.CartItems.Remove(cartItem);
            await _context.SaveChangesAsync();

        }


        //----------Helper function-------------
        public async Task<Cart> GetorCreateCart(Guid userId)
        {
            var cart = await _context.Carts
               .Include(c => c.CartItems)
               .ThenInclude(ci => ci.Product)
               .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart != null)
                return cart;
            cart = new Cart
            {
                UserId = userId
            };
            _context.Add(cart);
            await _context.SaveChangesAsync();
            return cart;
        }
    }
}
