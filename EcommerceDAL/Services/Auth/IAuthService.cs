using EcommerceDAL.DTO.Requests;
using EcommerceDAL.DTO.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceDAL.Services.Auth
{
    public interface IAuthService
    {
        Task<LoginResponse?> LoginAsync(LoginRequest loginRequest);

        Task<LoginResponse?> RefreshTokenAsync(string refreshToken);

        Task<bool> LogoutAsync(string refreshToken);
    }
}
