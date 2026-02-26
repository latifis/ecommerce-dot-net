using EcommerceBAL.Helpers;
using EcommerceDAL.Data;
using EcommerceDAL.DTO.Responses;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceDAL.Services.User.Impl
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<UserResponse>> GetAllUsers()
        {
            return await _context.MstUsers
                .Select(u => new UserResponse
                {
                    UserId = u.UserId,
                    UserName = u.UserName,
                    IsAdmin = u.IsAdmin
                })
                .ToListAsync();
        }

        public async Task<UserResponse?> GetById(Guid id)
        {
            var user = await _context.MstUsers.FindAsync(id);
            if (user == null)
            {
                return null;
            }

            return new UserResponse
            {
                UserId = user.UserId,
                UserName = user.UserName,
                IsAdmin = user.IsAdmin
            };
        }

        public async Task<UserResponse> CreateUser(string userName, string password, bool isAdmin)
        {
            var newUser = new Models.MstUser
            {
                UserId = Guid.NewGuid(),
                UserName = userName,
                Password = Utils.HashPassword(password),
                IsAdmin = isAdmin
            };
            _context.MstUsers.Add(newUser);
            await _context.SaveChangesAsync();
            return new UserResponse
            {
                UserId = newUser.UserId,
                UserName = newUser.UserName,
                IsAdmin = newUser.IsAdmin
            };
        }


        public async Task<UserResponse?> UpdateUser(Guid id, string userName, string existingPassword, string password, bool isAdmin)
        {
            var user = await _context.MstUsers.FindAsync(id);
            if (user == null)
            {
                return null;
            }
            if (!string.IsNullOrWhiteSpace(password) && !Utils.VerifyPassword(existingPassword, user.Password))
            {
                throw new UnauthorizedAccessException("Existing password is incorrect.");
            }
            user.UserName = string.IsNullOrWhiteSpace(userName) ? user.UserName : userName;            
            user.Password = string.IsNullOrWhiteSpace(password) ? user.Password : Utils.HashPassword(password);
            user.IsAdmin = isAdmin;

            if (userName != user.UserName || password != user.Password || isAdmin != user.IsAdmin)
            {
                user.UpdatedAt = DateTime.UtcNow;
                Console.WriteLine($"Changes detected, updating UpdatedAt timestamp.{user.UpdatedAt}");
            }

            await _context.SaveChangesAsync();

            return new UserResponse
            {
                UserId = user.UserId,
                UserName = user.UserName,
                IsAdmin = user.IsAdmin
            };
        }

        public async Task<bool> DeleteUser(Guid id)
        {
            var user = await _context.MstUsers.FindAsync(id);
            if (user == null)
            {
                return false;
            }
            _context.MstUsers.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
