using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceDAL.Models
{
    public class MstUserToken
    {
        [Key]
        public Guid TokenId { get; set; }

        public Guid UserId { get; set; }

        public string RefreshToken { get; set; }

        public DateTime ExpiredAt { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public MstUser User { get; set; }
    }
}
