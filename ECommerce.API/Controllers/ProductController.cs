using ECommerce.Application.Constants;
using ECommerce.Application.DTO.Product;
using ECommerce.Application.Interface;
using ECommerce.Application.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet("category/{categoryId:int}")]
        public async Task<IActionResult> GetProductsByCategory(int categoryId)
        {
            var result = await _productService.GetByCategoryAsync(categoryId);
            return Ok(ApiResponse<IEnumerable<ProductResponseDto>>.SuccessResponse(
                result,ApiMessages.ProductsFetched));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var result = await _productService.GetByIdAsync(id);

            return Ok(ApiResponse<ProductResponseDto>.SuccessResponse(
                result,ApiMessages.ProductFetched));
        }
        [Authorize(Roles ="Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateProduct(CreateProductDto dto)
        {
            await _productService.CreateAsync(dto);
            return Ok(ApiResponse<string>.SuccessResponse(
                null,ApiMessages.ProductCreated));
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateProduct(int id, UpdateProductDto dto)
        {
            await _productService.UpdateAsync(id, dto);
            return Ok(ApiResponse<string>.SuccessResponse(
                null,ApiMessages.ProductUpdated));
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            await _productService.DeleteAsync(id);
            return Ok(ApiResponse<string>.SuccessResponse(
                null,ApiMessages.ProductDeleted));
        }

        [HttpGet("paginated")]
        public async Task<IActionResult> GetPaginated([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var result = await _productService.GetPaginatedAsync(pageNumber, pageSize);

            return Ok(ApiResponse<IEnumerable<ProductResponseDto>>.SuccessResponse(
                result,
                ApiMessages.ProductsFetched
            ));
        }
    }
    
}
