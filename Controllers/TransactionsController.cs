using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TradeCore_APIs.DTOs.Transactions;
using TradeCore_APIs.Services.Interfaces;

namespace TradeCore_APIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionService _transactionService;

        public TransactionsController(ITransactionService TransactionService)
        {
            _transactionService = TransactionService;
        }

        /// <summary>
        /// Gets all transactions for the authenticated user.
        /// </summary>
        /// <returns>List of transactions.</returns>
        [HttpGet("my")]
        public async Task<ActionResult<IEnumerable<TransactionDto>>> GetUserTransactions()
        {
            var result = await _transactionService.GetUserTransactionsAsync(User);
            return Ok(result);
        }

        /// <summary>
        /// Gets a specific transaction by its ID.
        /// </summary>
        /// <param name="id">Transaction ID.</param>
        [HttpGet("{id}")]
        public async Task<ActionResult<TransactionDto>> GetTransactionById(int id)
        {
            var transaction = await _transactionService.GetTransactionByIdAsync(id);
            if (transaction == null) return NotFound("Transaction not found.");
            return Ok(transaction);
        }

        /// <summary>
        /// Gets all transactions (Admin only).
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<TransactionDto>>> GetAllTransactions()
        {
            var transactions = await _transactionService.GetAllTransactionsAsync();
            return Ok(transactions);
        }


        /// <summary>
        /// Creates a new transaction.
        /// </summary>
        /// <param name="dto">Transaction creation request.</param>
        [HttpPost]
        public async Task<ActionResult> CreateTransaction([FromBody] TransactionCreateDto dto)
        {
            var success = await _transactionService.CreateTransactionAsync(User, dto);
            if (!success) return BadRequest("Unable to create transaction.");
            return Ok("Transaction created successfully.");
        }
    }
}
