using System.Security.Claims;
using System.Transactions;
using Microsoft.EntityFrameworkCore;
using TradeCore_APIs.Data;
using TradeCore_APIs.DTOs.Transactions;
using TradeCore_APIs.Entities;
using TradeCore_APIs.Services.Interfaces;

namespace TradeCore_APIs.Services.Implementations
{
    public class TransactionService : ITransactionService
    {

        private readonly TradeCoreDbContext _db;

        public TransactionService(TradeCoreDbContext db)
        {
            _db = db;
        }

        public async Task<bool> CreateTransactionAsync(ClaimsPrincipal user, TransactionCreateDto dto)
        {
            var userIdStr = user.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userIdStr)) 
            {
                return false;
            }

            int userId = int.Parse(userIdStr);

            // Get wallet by user id
            var wallet = await _db.Wallets.FirstOrDefaultAsync(w => w.UserId == userId);

            if (wallet == null)
            {
                return false;
            }
                

            // Apply balance change based on type

            string TransactionStatus = "Pending";

            if (dto.Type.Equals("withdraw", StringComparison.OrdinalIgnoreCase))
            {
                if (wallet.Balance < dto.Amount)
                {
                    TransactionStatus = "Failed";
                }
                else
                {
                    wallet.Balance -= dto.Amount;

                    TransactionStatus = "Completed";
                }

                
            }
            else if (dto.Type.Equals("deposit", StringComparison.OrdinalIgnoreCase))
            {
                wallet.Balance += dto.Amount;

                TransactionStatus = "Completed";
            }
            else
            {
                return false; 
            }


            var transaction = new Entities.Transaction
            {
                WalletId = wallet.Id,
                Type = dto.Type,
                Amount = dto.Amount,
                Status = TransactionStatus
            };

            _db.Transactions.Add(transaction);
            await _db.SaveChangesAsync();
            return true;

        }

        public async Task<IEnumerable<TransactionDto>> GetAllTransactionsAsync()
        {
            return await _db.Transactions
                .Select(t => new TransactionDto
                {
                    Id = t.Id,
                    WalletId = t.WalletId,
                    Type = t.Type,
                    Amount = t.Amount,
                    CreatedAt = t.CreatedAt,
                    Status = t.Status

                })
                .ToListAsync();
        }

        public async Task<TransactionDto?> GetTransactionByIdAsync(int id)
        {
            var transaction = await _db.Transactions.FindAsync(id);
            if (transaction == null)
            {
                return null;
            }
            return new TransactionDto
            {
                Id = transaction.Id,
                WalletId = transaction.WalletId,
                Type = transaction.Type,
                Amount = transaction.Amount,
                CreatedAt = transaction.CreatedAt,
                Status = transaction.Status
            };
        }

        public async Task<IEnumerable<TransactionDto?>> GetUserTransactionsAsync(ClaimsPrincipal user)
        {
            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return null;
            }
            
            return await _db.Transactions
                .Where(t => t.Wallet.UserId == int.Parse(userId))
                .Select(t => new TransactionDto
                {
                    Id = t.Id,
                    WalletId = t.WalletId,
                    Type = t.Type,
                    Amount = t.Amount,
                    CreatedAt = t.CreatedAt,
                    Status = t.Status

                })
                .ToListAsync();
        }
    }
}
