using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceDAL.Models
{
    public class MstProduct
    {
        [Key]
        public Guid ProductId { get; set; } = Guid.NewGuid();

        public string ProductName { get; set; }

        public decimal Price { get; set; }

        public Guid ProductTypeId { get; set; }

        public MstProductType? ProductType { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
