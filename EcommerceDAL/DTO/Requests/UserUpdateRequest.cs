using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceDAL.DTO.Requests
{
    public class UserUpdateRequest
    {
        public string UserName { get; set; } = string.Empty;

        public string ExistingPassword { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public bool IsAdmin { get; set; }
    }
}
