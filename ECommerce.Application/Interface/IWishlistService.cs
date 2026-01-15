using ECommerce.Application.DTO.Wishlist;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Interface
{
    public interface IWishlistService
    {
        Task AddAsync(Guid userId, int productId);
        Task RemoveAsync(Guid userId, int productId);
        Task<IEnumerable<WishlistItemResponseDto>> GetMyWishlistAsync(Guid userId);
        Task AddToCartAsync(Guid userId, int productId);

    }
}
