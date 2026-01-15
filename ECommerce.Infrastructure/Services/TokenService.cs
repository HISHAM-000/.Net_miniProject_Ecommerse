using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using ECommerce.Application.Interface;
using ECommerce.Domain.Entities;

namespace ECommerce.Infrastructure.Services
{
    public class TokenService:ITokenService
    {
       public string GenerateRefreshToken()
        {
            return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        }

        public void SetRefreshToken(User user)
        {
            user.RefreshToken = GenerateRefreshToken();
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
        }

        public bool IsRefreshTokenValid(User user,string refreshToken)
        {
           return user.RefreshToken == refreshToken &&
                user.RefreshTokenExpiry != null &&
                user.RefreshTokenExpiry > DateTime.UtcNow;
        }
    }
}
