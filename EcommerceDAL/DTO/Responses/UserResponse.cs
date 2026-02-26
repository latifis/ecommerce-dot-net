using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceDAL.DTO.Responses
{
    public class UserResponse
    {
        public Guid UserId { get; set; }

        public string UserName { get; set; }

        public bool IsAdmin { get; set; }
    }
}
