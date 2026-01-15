using ECommerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Interface
{
    public interface ITokenService
    {
        string GenerateRefreshToken();
        void SetRefreshToken(User user);
        bool IsRefreshTokenValid(User user, string refreshToken);
    }
}
