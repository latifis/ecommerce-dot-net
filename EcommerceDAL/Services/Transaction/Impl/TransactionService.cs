using EcommerceDAL.Data;
using EcommerceDAL.DTO.Requests;
using EcommerceDAL.DTO.Responses;
using EcommerceDAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceDAL.Services.Transaction.Impl
{
    public class TransactionService : ITransactionService
    {
        private readonly AppDbContext _context;

        public TransactionService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> AddTransaction(TransactionCreateRequest transactionCreateRequest)
        {
            try
            {
                var sql = "CALL prc_add_transaction({0}, {1})";
                await _context.Database.ExecuteSqlRawAsync(sql, transactionCreateRequest.UserId, transactionCreateRequest.ProductId);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public async Task<IEnumerable<TransactionDetailResponse>> GetAllTransactions()
        {
            var transactions = await _context.Set<TransactionDetailResponse>()
                .FromSqlRaw("SELECT * FROM vw_transaction_detail")
                .ToListAsync();
            return transactions;
        }

        public async Task<IEnumerable<TransactionWithProductResponse>> GetTransactionsByUserId(Guid userId)
        {
            var transactions = await _context.TrnTransactions
                .Where(t => t.UserId == userId)
                .Include(t => t.Product)
                .AsNoTracking()
                .Select(t => new TransactionWithProductResponse
                {
                    TransactionId = t.TransactionId,
                    ProductId = t.ProductId,
                    ProductName = t.Product.ProductName,
                    Price = t.Product.Price,
                    CreatedAt = t.CreatedAt
                })
                .ToListAsync();

            return transactions;
        }
    }
}
