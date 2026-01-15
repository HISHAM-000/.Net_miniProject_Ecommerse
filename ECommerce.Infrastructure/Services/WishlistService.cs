using ECommerce.Application.DTO.Wishlist;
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
    public class WishlistService:IWishlistService
    {
        private readonly AppDbContext _context;
        public WishlistService(AppDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Guid userId,int productId)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(c => c.Id == productId && !c.IsDeleted);
            if (product == null)
                throw new NotFoundException("Product not found or removed");

            var wishlist = await _context.Wishlists
                .Include(c => c.WishlistItems)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (wishlist == null)
            {
                wishlist = new Wishlist { UserId = userId };
                _context.Wishlists.Add(wishlist);
            }
            if (wishlist.WishlistItems.Any(x => x.ProductId == productId))
                throw new BadRequestException("Product already in wishlist");

            wishlist.WishlistItems.Add(new WishlistItem
            {
                ProductId = productId
            });
            await _context.SaveChangesAsync();
        }

        public async Task RemoveAsync(Guid userId, int productId)
        {
            var wishlistItem = await _context.WishlistItems
                .Include(c => c.Wishlist)
                .FirstOrDefaultAsync(c =>c.ProductId == productId && c.Wishlist.UserId == userId);

            if (wishlistItem == null)
                throw new NotFoundException("Product not found in wishlist");

            _context.WishlistItems.Remove(wishlistItem);
            await _context.SaveChangesAsync();

        }

        public async Task<IEnumerable<WishlistItemResponseDto>> GetMyWishlistAsync(Guid userId)
        {
            return await _context.WishlistItems
                .Where(c => c.Wishlist.UserId == userId)
                .Select(c => new WishlistItemResponseDto
                {
                    ProductId = c.ProductId,
                    ProductName = c.Product == null ? "Product Removed" : c.Product.Name,
                    Price = c.Product == null ? 0 : c.Product.Price
                }).ToListAsync();
                
        }

        public async Task AddToCartAsync(Guid userId, int productId)
        {
            try
            {
                var wishlistItem = await _context.WishlistItems
                    .Include(c => c.Wishlist)
                    .FirstOrDefaultAsync(c => c.Wishlist.UserId == userId && c.ProductId == productId);

                if (wishlistItem == null)
                    throw new NotFoundException("Product not found in wishlist");



                var cart = await _context.Carts
                    .Include(c => c.CartItems)
                    .FirstOrDefaultAsync(c => c.UserId == userId);

                if (cart == null)
                {
                    cart = new Cart
                    {
                        UserId = userId,
                        CartItems = new List<CartItem>()
                    };
                    _context.Carts.Add(cart);
                    await _context.SaveChangesAsync();
                }


                var product = await _context.Products
                    .FirstOrDefaultAsync(c => c.Id == productId);

                if (product == null)
                    throw new NotFoundException("Product not found");

                var cartItem = await _context.CartItems
                    .FirstOrDefaultAsync(c => c.CartId == cart.Id && c.ProductId == productId);

                if (cartItem != null)
                {
                    cartItem.Quantity += 1;
                }
                else
                {
                    cart.CartItems.Add(new CartItem
                    {
                        CartId = cart.Id,
                        ProductId = productId,
                        Quantity = 1,
                        UnitPrice = product.Price
                    });
                }
                _context.WishlistItems.Remove(wishlistItem);
                await _context.SaveChangesAsync();
            }catch(Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }
        }
    }
}
