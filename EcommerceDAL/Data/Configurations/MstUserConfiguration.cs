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
    public class MstUserConfiguration : IEntityTypeConfiguration<MstUser>
    {
        public void Configure(EntityTypeBuilder<MstUser> builder)
        {
            builder.ToTable("mst_user");

            builder.HasKey(u => u.UserId);
            builder.Property(u => u.UserId)
                .HasColumnName("user_id")
                .IsRequired();
            builder.Property(u => u.UserName)
                .HasColumnName("username")
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(u => u.Password)
                .HasColumnName("password")
                .IsRequired()
                .HasMaxLength(255);
            builder.Property(u => u.UpdatedAt)
                .HasColumnType("timestamp")
                .HasColumnName("updated_at");
            builder.Property(u => u.IsAdmin)
                .HasColumnName("is_admin")
                .IsRequired();
        }
    }
}
