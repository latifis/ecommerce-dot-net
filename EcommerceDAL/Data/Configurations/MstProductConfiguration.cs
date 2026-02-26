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
    public class MstProductConfiguration : IEntityTypeConfiguration<MstProduct>
    {
        public void Configure(EntityTypeBuilder<MstProduct> builder)
        {
            builder.ToTable("mst_product");

            builder.HasKey(p => p.ProductId);
            builder.Property(p => p.ProductId)
                .HasColumnName("product_id")
                .IsRequired();
            builder.Property(p => p.ProductName)
                .HasColumnName("product_name")
                .IsRequired()
                .HasMaxLength(200);
            builder.Property(p => p.Price)
                .HasColumnName("price")
                .IsRequired()
                .HasColumnType("decimal(18,2)");
            builder.Property(p => p.ProductTypeId)
                .HasColumnName("product_type_id")
                .IsRequired();
            builder.Property(p => p.UpdatedAt)
                .HasColumnName("updated_at");
        }
    }
}
