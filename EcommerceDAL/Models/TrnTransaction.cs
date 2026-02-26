using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceDAL.Models
{
    public class TrnTransaction
    {

        [Key]
        public Guid TransactionId { get; set; } = Guid.NewGuid();

        public Guid UserId { get; set; }

        public Guid ProductId { get; set; }

        public MstProduct? Product { get; set; }

        public DateTime? CreatedAt { get; set; }
    }
}
