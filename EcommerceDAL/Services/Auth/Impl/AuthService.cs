using EcommerceBAL.Helpers;
using EcommerceDAL.Data;
using EcommerceDAL.DTO.Requests;
using EcommerceDAL.DTO.Responses;
using EcommerceDAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceDAL.Services.Auth.Impl
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly JwtUtils _jwtUtils;

        public AuthService(AppDbContext context, JwtUtils jwtUtils)
        {
            _context = context;
            _jwtUtils = jwtUtils;
        }

        public async Task<LoginResponse?> LoginAsync(LoginRequest loginRequest)
        {
            var user = await _context.MstUsers
                .FirstOrDefaultAsync(u => u.UserName == loginRequest.UserName);

            if (user == null || !BCrypt.Net.BCrypt.Verify(loginRequest.Password, user.Password))
            {
                return null;
            }

            var accessToken = _jwtUtils.GenerateAccessToken(user.UserId, user.UserName, user.IsAdmin);
            var refreshToken = _jwtUtils.GenerateRefreshToken();

            var token = new MstUserToken
            {
                UserId = user.UserId,
                RefreshToken = refreshToken,
                ExpiredAt = DateTime.UtcNow.AddDays(7),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.MstUserTokens.Add(token);
            await _context.SaveChangesAsync();

            return new LoginResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                UserId = user.UserId,
                Username = user.UserName,
                IsAdmin = user.IsAdmin
            };
        }

        public async Task<bool> LogoutAsync(string refreshToken)
        {
            var token = await _context.MstUserTokens
                .FirstOrDefaultAsync(t => t.RefreshToken == refreshToken);

            if(token == null)
            {
                return false;
            }

            _context.MstUserTokens.Remove(token);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<LoginResponse?> RefreshTokenAsync(string refreshToken)
        {
            var token = await _context.MstUserTokens
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.RefreshToken == refreshToken && t.ExpiredAt > DateTime.UtcNow);

            if (token == null)
            {
                return null;
            }

            var user = token.User;
            var newAccessToken = _jwtUtils.GenerateAccessToken(user.UserId, user.UserName, user.IsAdmin);
            var newRefreshToken = _jwtUtils.GenerateRefreshToken();

            token.RefreshToken = newRefreshToken;
            token.ExpiredAt = DateTime.UtcNow.AddDays(7);
            token.UpdatedAt = DateTime.UtcNow;

            _context.MstUserTokens.Update(token);
            await _context.SaveChangesAsync();

            return new LoginResponse
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken,
                UserId = user.UserId,
                Username = user.UserName,
                IsAdmin = user.IsAdmin
            };
        }
    }
}
