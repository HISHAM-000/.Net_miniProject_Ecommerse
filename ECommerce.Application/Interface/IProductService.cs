using ECommerce.Application.DTO.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Interface
{
    public interface IProductService
    {
        Task<IEnumerable<ProductResponseDto>> GetByCategoryAsync(int categoryId);
        Task<ProductResponseDto> GetByIdAsync(int id);
        Task CreateAsync(CreateProductDto dto);
        Task UpdateAsync(int id, UpdateProductDto dto);
        Task DeleteAsync(int id);
        Task<IEnumerable<ProductResponseDto>> GetPaginatedAsync(int pageNumber, int pageSize);
    }
}
