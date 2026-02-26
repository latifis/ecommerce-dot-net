using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceDAL.Models
{
    public class MstProductType
    {
        [Key]
        public Guid ProductTypeId { get; set; }

        public string TypeName { get; set; }

        public ICollection<MstProduct> Products { get; set; }
    }
}
