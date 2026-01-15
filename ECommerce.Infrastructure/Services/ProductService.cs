using ECommerce.Application.DTO.Product;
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
    public class ProductService:IProductService
    {
        private readonly AppDbContext _context;
        public ProductService(AppDbContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<ProductResponseDto>> GetByCategoryAsync(int categoryId)
        {
            var categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == categoryId);

            if (!categoryExists)
                throw new BadRequestException("Category does not exist");

            return await _context.Products
                .Where(p => p.CategoryId == categoryId)
                .Include(p => p.Category)
                .Select(p => new ProductResponseDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    Stock = p.Stock,
                    ImageUrl = p.ImageUrl,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category.Name
                })
                .ToListAsync();
        }

        public async Task<ProductResponseDto> GetByIdAsync(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                throw new NotFoundException("Product not found");

            return new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Stock = product.Stock,
                ImageUrl = product.ImageUrl,
                CategoryId = product.CategoryId,
                CategoryName = product.Category.Name
            };
        }

        public async Task CreateAsync(CreateProductDto dto)
        {
            var Categoryexist = await _context.Categories.AnyAsync(x=>x.Id == dto.CategoryId);
            if (!Categoryexist)
                throw new BadRequestException("Invalid category");
            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                Stock = dto.Stock,
                ImageUrl = dto.ImageUrl,
                CategoryId = dto.CategoryId
            };
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(int id, UpdateProductDto dto)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                throw new NotFoundException("Product not found");

            if (product.IsDeleted)
                throw new BadRequestException("Cannot update deleted item");

            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.Stock = dto.Stock;
            product.ImageUrl = dto.ImageUrl;
            product.CategoryId = dto.CategoryId;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            
            

                var product = await _context.Products.FindAsync(id);

                if (product == null || product.IsDeleted)
                    throw new NotFoundException("Product not found");

                product.IsDeleted = true;

                await _context.SaveChangesAsync();
            }
            
 

        public async Task<IEnumerable<ProductResponseDto>> GetPaginatedAsync(int pageNumber, int pageSize)
        {
            if (pageNumber <= 0) pageNumber = 1;
            if (pageSize <= 0) pageSize = 10;

            var skip = (pageNumber - 1) * pageSize;

            var products = await _context.Products
                .Include(p => p.Category)
                .OrderBy(p => p.Id)
                .Skip(skip)
                .Take(pageSize)
                .Select(p => new ProductResponseDto
                    {
                        Id = p.Id,
                        Name = p.Name,  
                        Price = p.Price,
                        Description = p.Description,
                        CategoryName = p.Category.Name
                    })
                    .ToListAsync();

            return products;
        }


    }
}
