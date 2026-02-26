using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceDAL.DTO.Responses
{
    public class ProductResponse
    {
        public Guid ProductId { get; set; }

        public string ProductName { get; set; }

        public decimal Price { get; set; }
       
        public Guid ProductTypeId { get; set; }

        public string? ProductTypeName { get; set; }
    }
}
