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
    public class MstProductTypeConfiguration : IEntityTypeConfiguration<MstProductType>
    {
        public void Configure(EntityTypeBuilder<MstProductType> builder)
        {
            builder.ToTable("mst_product_type");

            builder.HasKey(pt => pt.ProductTypeId);
              builder.Property(pt => pt.ProductTypeId)
                .HasColumnName("product_type_id")
                .IsRequired();
            builder.Property(pt => pt.TypeName)
                .HasColumnName("type_name")
                .IsRequired()
                .HasMaxLength(100);
            builder.HasMany(pt => pt.Products)
                .WithOne(p => p.ProductType)
                .HasForeignKey(p => p.ProductTypeId);
        }
    }
}
