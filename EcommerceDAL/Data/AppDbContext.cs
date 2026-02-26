using EcommerceDAL.DTO.Responses;
using EcommerceDAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceDAL.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<MstUser> MstUsers { get; set; }
        public DbSet<MstProduct> MstProducts { get; set; }
        public DbSet<MstProductType> MstProductTypes { get; set; }
        public DbSet<MstUserToken> MstUserTokens { get; set; }
        public DbSet<TrnTransaction> TrnTransactions { get; set; }
        public DbSet<TransactionDetailResponse> TransactionDetailResponses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Apply all configurations from the current assembly
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
            //modelBuilder.Entity<MstProduct>().ToTable("mst_product");
            //modelBuilder.Entity<MstUser>().ToTable("mst_user");
            //modelBuilder.Entity<MstProductType>().ToTable("mst_product_type");

            //base.OnModelCreating(modelBuilder);
        }
    }
}
