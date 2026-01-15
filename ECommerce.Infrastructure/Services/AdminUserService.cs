using ECommerce.Application.DTO.User;
using ECommerce.Application.Exceptions;
using ECommerce.Application.Interface;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Services
{
    public class AdminUserService:IAdminUserService
    {
        private readonly AppDbContext _context;
        public AdminUserService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<UserResponseDto>> GetAllUsersAsync()
        {
            var users = await _context.Users
                .Select(c => new UserResponseDto
                {
                    Id = c.Id,
                    FullName = c.FullName,
                    Email = c.Email,
                    Role = c.Role.ToString(),
                    IsBlocked = c.IsBlocked
                }).ToListAsync();
            return users;
        }

        public async Task<UserResponseDto> GetUserByIdAsync(Guid userId)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(c => c.Id == userId);

            if (user == null)
                throw new NotFoundException("User not found");
            return new UserResponseDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role.ToString(),
                IsBlocked = user.IsBlocked
            };
        }

        public async Task BlockUserAsync(Guid userId)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(c => c.Id == userId);

            if (user == null)
                throw new NotFoundException("User not found");
            user.IsBlocked = true;
            await _context.SaveChangesAsync();
        }

        public async Task UnblockUserAsync(Guid userId)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(c => c.Id == userId);

            if (user == null)
                throw new NotFoundException("User not found");
            user.IsBlocked = false;
            await _context.SaveChangesAsync();
        }
    }
}
