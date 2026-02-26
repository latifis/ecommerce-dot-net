using EcommerceBAL.Responses;
using EcommerceDAL.DTO.Requests;
using EcommerceDAL.Services.Product;
using EcommerceDAL.Services.Product.impl;
using EcommerceDAL.Services.ProductType;
using EcommerceDAL.Services.Transaction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceAPI.Controllers
{
    [ApiController]
    [Route("[Controller]")]
    //[Authorize]
    public class TransactionController : ControllerBase
    {
        private readonly ITransactionService _transactionService;

        public TransactionController(ITransactionService transactionService)
        {
            _transactionService = transactionService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTransactions()
        {
            var products = await _transactionService.GetAllTransactions();
            return Ok(BaseResponse<object>.Success(products, "Transactions Retrieved Successfully"));
        }

        [HttpGet]
        [Route("{id:guid}")]
        public async Task<IActionResult> GetTransactionsByUserId(Guid id)
        {
            var transactions = await _transactionService.GetTransactionsByUserId(id);
            if (transactions == null)
            {
                return NotFound(BaseResponse<object>.Failure("Transactions Not Found"));
            }

            return Ok(BaseResponse<object>.Success(transactions, "Transactions Retrieved Successfully"));
        }

        [HttpPost]
        public async Task<IActionResult> CreateTransaction([FromBody] TransactionCreateRequest transactionCreateRequest)
        {
            var transaction = await _transactionService.AddTransaction(transactionCreateRequest);
            return Ok(BaseResponse<object>.Success(transaction, "Transaction Created Successfully"));
        }
    }
}
