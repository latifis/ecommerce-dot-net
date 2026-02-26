using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace EcommerceDAL.Models
{
    public class MstUser
    {
        [Key]
        public Guid UserId { get; set; } = Guid.NewGuid();

        public string UserName { get; set; }

        public string Password { get; set; }

        public bool IsAdmin { get; set; }

        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
