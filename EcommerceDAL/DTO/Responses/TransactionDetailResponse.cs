using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceDAL.DTO.Responses
{
    [Keyless]
    public class TransactionDetailResponse
    {
        [Column("transaction_id")]
        public Guid TransactionId { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("user_id")]
        public Guid UserId { get; set; }

        [Column("username")]
        public string Username { get; set; }

        [Column("product_id")]
        public Guid ProductId { get; set; }

        [Column("product_name")]
        public string ProductName { get; set; }

        [Column("price")]
        public decimal Price { get; set; }

        [Column("product_type")]
        public string ProductType { get; set; }
    }
}
