using System.Security.Claims;
using TradeCore_APIs.DTOs.Transactions;

namespace TradeCore_APIs.Services.Interfaces
{
    public interface ITransactionService
    {
        Task<IEnumerable<TransactionDto>> GetAllTransactionsAsync();

        Task<IEnumerable<TransactionDto>> GetUserTransactionsAsync(ClaimsPrincipal user);

        Task<bool> CreateTransactionAsync(ClaimsPrincipal user, TransactionCreateDto dto);

        Task<TransactionDto?> GetTransactionByIdAsync(int id);
    }
}
