using ECommerce.Application.DTO.Cart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Interface
{
    public interface ICartService
    {
        Task<CartResponseDto> GetCartAsync(Guid userId);
        Task AddToCartAsync(Guid userId, AddToCartDto dto);
        Task UpdateCartItemAsync(Guid userId, int cartItemId, UpdateCartItemDto dto);
        Task RemoveCartItemAsync(Guid userId, int cartItemId);
    }
}
