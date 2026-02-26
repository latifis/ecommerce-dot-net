using EcommerceDAL.DTO.Requests;
using EcommerceDAL.DTO.Responses;
using EcommerceDAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceDAL.Services.Transaction
{
    public interface ITransactionService
    {
        Task<bool> AddTransaction(TransactionCreateRequest transactionCreateRequest);

        Task<IEnumerable<TransactionDetailResponse>> GetAllTransactions();

        Task<IEnumerable<TransactionWithProductResponse>> GetTransactionsByUserId(Guid userId);
    }
}
