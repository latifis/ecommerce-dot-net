using EcommerceDAL.DTO.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceDAL.Services.User
{
    public interface IUserService
    {
        Task<IEnumerable<UserResponse>> GetAllUsers();
        
        Task<UserResponse?> GetById(Guid id);

        Task<UserResponse> CreateUser(string userName, string password, bool isAdmin);

        Task<UserResponse?> UpdateUser(Guid id, string userName, string existingPassword, string password, bool isAdmin);

        Task<bool> DeleteUser(Guid id);
    }
}
