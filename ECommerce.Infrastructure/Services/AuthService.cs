using BCrypt.Net;
using ECommerce.Application.DTO.Auth;
using ECommerce.Application.Exceptions;
using ECommerce.Application.Interface;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;
using ECommerce.Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace ECommerce.Infrastructure.Services
{
    public class AuthService:IAuthService
    {
        private readonly AppDbContext _context;
        private readonly JwtService _jwtService;
        private readonly ITokenService _tokenService;
        private readonly IConfiguration _config;

        public AuthService(AppDbContext context,JwtService jwtService,ITokenService tokenService,IConfiguration config)
        {
            _context = context;
            _jwtService = jwtService;
            _tokenService = tokenService;
            _config = config;
        }
        public async Task SignUpAsync(SignUpDto dto)
        {

            var normalizedEmail = dto.Email.ToUpperInvariant();
            if (await _context.Users.AnyAsync(e => e.NormalizedEmail == normalizedEmail))
                throw new BadRequestException("Email already exists");
            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                NormalizedEmail = normalizedEmail,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = UserRole.User
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        public async Task<LoginResponseDto>UserLoginAsync(LoginDto dto)
        {
            var user = await ValidateUser(dto, UserRole.User);
            if (user.IsBlocked)
                throw new UnauthorizedAccessException("Your account has been blocked by the admin");

            _tokenService.SetRefreshToken(user);
            await _context.SaveChangesAsync();
            var expiresInMinutes = _config.GetValue<int>("Jwt:ExpiresInMinutes");
            return new LoginResponseDto
            {
                JwtToken = _jwtService.GenerateToken(user),
                RefreshToken = user.RefreshToken!,
                ExpiresIn = expiresInMinutes * 60,
                UserId = user.Id,
                Role = user.Role.ToString()
            };

        }
        public async Task<LoginResponseDto> AdminLoginAsync(LoginDto dto)
        {
            var user = await ValidateUser(dto, UserRole.Admin);
            _tokenService.SetRefreshToken(user);
            await _context.SaveChangesAsync();
            var expiresInMinutes = _config.GetValue<int>("Jwt:ExpiresInMinutes"); 
            return new LoginResponseDto
            {
                JwtToken = _jwtService.GenerateToken(user),
                RefreshToken = user.RefreshToken!,
                ExpiresIn = expiresInMinutes * 60,
                UserId = user.Id,
                Role = user.Role.ToString()
                
            };
        }
        private async Task<User> ValidateUser(LoginDto dto,UserRole role)
        {
            var normalizedEmail = dto.Email.ToUpperInvariant();
            var user = await _context.Users.FirstOrDefaultAsync(e => e.NormalizedEmail == normalizedEmail && e.Role == role);

            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password ,user.PasswordHash))
                throw new UnauthorizedException("Invalid Credentials");
            return user;
        }

        public async Task<LoginResponseDto> RefreshTokenAsync(RefreshTokenDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.RefreshToken == dto.RefreshToken);
            if (user == null || !_tokenService.IsRefreshTokenValid(user, dto.RefreshToken))
                throw new UnauthorizedException("Invalid refresh token.");

            _tokenService.SetRefreshToken(user);
            await _context.SaveChangesAsync();
            var expiresInMinutes = _config.GetValue<int>("Jwt:ExpiresInMinutes");
            return new LoginResponseDto
            {
                JwtToken = _jwtService.GenerateToken(user),
                RefreshToken = user.RefreshToken!,
                ExpiresIn = expiresInMinutes * 60,
                UserId = user.Id,
                Role = user.Role.ToString()
            };
        }
    }
}
