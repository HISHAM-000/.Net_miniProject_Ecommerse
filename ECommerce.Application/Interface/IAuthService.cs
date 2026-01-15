using ECommerce.Application.DTO.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Interface
{
    public interface IAuthService
    {
        Task SignUpAsync(SignUpDto dto);
        Task<LoginResponseDto> UserLoginAsync(LoginDto dto);
        Task<LoginResponseDto> AdminLoginAsync(LoginDto dto);
        Task<LoginResponseDto> RefreshTokenAsync(RefreshTokenDto dto);
    }
}
