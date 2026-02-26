using EcommerceDAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceDAL.Data.Configurations
{
    public class TrnTransactionConfiguration : IEntityTypeConfiguration<TrnTransaction>
    {
        public void Configure(EntityTypeBuilder<TrnTransaction> builder)
        {
            builder.ToTable("trn_transaction");

            builder.HasKey(p => p.TransactionId);
            builder.Property(p => p.TransactionId)
                .HasColumnName("transaction_id")
                .IsRequired();
            builder.Property(p => p.ProductId)
                .HasColumnName("product_id")
                .IsRequired();
            builder.Property(p => p.UserId)
                .HasColumnName("user_id")
                .IsRequired();
            builder.Property(p => p.CreatedAt)
                .HasColumnName("created_at");
        }
    }
}
