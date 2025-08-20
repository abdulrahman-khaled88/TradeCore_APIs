using System;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TradeCore_APIs.Data;
using TradeCore_APIs.DTOs.Wallets;
using TradeCore_APIs.Entities;
using TradeCore_APIs.Services.Interfaces;

namespace TradeCore_APIs.Services.Implementations
{
    public class WalletService : IWalletService
    {
        private readonly TradeCoreDbContext _db;

        public WalletService(TradeCoreDbContext db)
        {
            _db = db;
        }
        public async Task<bool> CreateWalletAsync(ClaimsPrincipal user, WalletCreateUpdateDto dto)
        {
            var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                return false; // No claim found
            }

            var wallet = new Wallet
            {
                UserId = int.Parse(userId),
                Currency = dto.Currency,
                Balance = dto.Balance
            };

            _db.Wallets.Add(wallet);
            await _db.SaveChangesAsync();

            return true;
        }



        public async Task<bool> DeleteWalletAsync(int id)
        {
            var wallet = await _db.Wallets.FirstOrDefaultAsync(w => w.Id == id);
            if (wallet == null)
            {
                return false;
            }
            _db.Wallets.Remove(wallet);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<WalletDto?>> GetAllWalletsAsync()
        {
            return await _db.Wallets
                         .Select(w => new WalletDto
                         {
                             UserId = w.UserId,
                             Currency = w.Currency,
                             Balance = w.Balance
                         })
                         .ToListAsync();
        }


        public async Task<WalletDto?> GetMyWalletAsync(ClaimsPrincipal user)
        {
            // Try to get userId from claims
            if (!int.TryParse(user.FindFirst(ClaimTypes.NameIdentifier)?.Value, out int userId))
            {
                return null; 
            }

            
            var wallet = await _db.Wallets
                .FirstOrDefaultAsync(w => w.UserId == userId);

            if (wallet == null)
            {
                return null; 
            }

            return new WalletDto
            {
                UserId = wallet.UserId,
                Currency = wallet.Currency,
                Balance = wallet.Balance
            };
        }


        public async Task<WalletDto?> GetWalletByIdAsync(int id)
        {
            var wallet = await _db.Wallets
                .FirstOrDefaultAsync(w => w.Id == id);

            if (wallet == null)
            {
                return null;
            }
                

            return new WalletDto
            {
                UserId = wallet.UserId,
                Currency = wallet.Currency,
                Balance = wallet.Balance
            };
        }

        public async Task<bool> UpdateWalletAsync(int id, WalletCreateUpdateDto dto)
        {
            var wallet = await _db.Wallets.FirstOrDefaultAsync(w => w.Id == id);
            if (wallet == null) return false;

            wallet.Currency = dto.Currency;
            wallet.Balance = dto.Balance;

            await _db.SaveChangesAsync();
            return true;
        }


    }
}
