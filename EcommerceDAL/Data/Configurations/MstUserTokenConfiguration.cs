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
    public class MstUserTokenConfiguration : IEntityTypeConfiguration<MstUserToken>
    {
        public void Configure(EntityTypeBuilder<MstUserToken> builder)
        {
            builder.ToTable("mst_user_token");
            builder.HasKey(x => x.TokenId);

            builder.Property(x => x.TokenId)
                .HasColumnName("token_id");

            builder.Property(x => x.UserId)
                .HasColumnName("user_id")
                .IsRequired();

            builder.Property(x => x.RefreshToken)
                .HasColumnName("refresh_token")
                .IsRequired();

            builder.Property(x => x.ExpiredAt)
                .HasColumnName("expired_at")
                .HasColumnType("timestamp with time zone")
                .IsRequired();

            builder.Property(x => x.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("timestamp with time zone")
                .IsRequired();

            builder.Property(x => x.UpdatedAt)
                .HasColumnName("updated_at")
                .HasColumnType("timestamp with time zone")
                .IsRequired();

            builder.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
