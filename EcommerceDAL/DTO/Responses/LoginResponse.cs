using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceDAL.DTO.Responses
{
    public class LoginResponse
    {
        public Guid UserId { get; set; }

        public string Username { get; set; }

        public bool IsAdmin { get; set; }

        public string Role => IsAdmin ? "Admin" : "User";

        public string AccessToken { get; set; }

        public string RefreshToken { get; set; }
    }
}
