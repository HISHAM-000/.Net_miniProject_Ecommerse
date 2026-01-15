using ECommerce.Application.DTO.Category;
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
    public class CategoryService:ICategoryService
    {
        private readonly AppDbContext _context;
        public CategoryService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<CategoryResponseDto>> GetAllAsync()
        {
            return await _context.Categories
                .Select(s => new CategoryResponseDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Description = s.Description
                }).ToListAsync();
          
        }

        public async Task<CategoryResponseDto> GetByIdAsync(int id)
        {
            var category =await  _context.Categories.FirstOrDefaultAsync(x=>x.Id ==id);
            if (category == null)
                throw new NotFoundException("Category not found");

            return new CategoryResponseDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description
            };
        }

        public async Task CreateAsync(CreateCategoryDto dto)
        {
            var exist = await _context.Categories.AnyAsync(x => x.Name.ToLower() == dto.Name.ToLower());
            if (exist)
                throw new AlreadyExistsException("Category already exists");
            var category = new Category
            {                                                                   
                Name = dto.Name,
                Description = dto.Description
            };
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();


        }

        public async Task UpdateAsync(int id, UpdateCategoryDto dto)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
                throw new NotFoundException("Category not found");

            if (category.IsDeleted)
                throw new BadRequestException("Cannot update deleted item");

            category.Name = dto.Name;
            category.Description = dto.Description;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null || category.IsDeleted)
                throw new NotFoundException("Category not found");

            category.IsDeleted = true;
            await _context.SaveChangesAsync();
        }
    }
}
