using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceDAL.DTO.Requests
{
    public class TransactionCreateRequest
    {
        public Guid UserId { get; set; }

        public Guid ProductId { get; set; }
    }
}
