using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceDAL.DTO.Responses
{
    public class ProductTypeResponse
    {
        public Guid ProductTypeId { get; set; }

        public string TypeName { get; set; }
    }
}
