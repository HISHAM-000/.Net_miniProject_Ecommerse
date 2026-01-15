using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.DTO.Auth
{
    public class LoginResponseDto
    {
        public string JwtToken { get; set; } = null!;
        public string RefreshToken { get; set; } = null!;
        public int ExpiresIn { get; set; }

        public Guid UserId { get; set; }
        public string Role { get; set; } = null!;
    }
}
