using System.Security.Claims;
using TradeCore_APIs.DTOs.Wallets;
using TradeCore_APIs.Entities;

namespace TradeCore_APIs.Services.Interfaces
{
    public interface IWalletService
    {
        Task<IEnumerable<WalletDto?>> GetAllWalletsAsync();
        Task<WalletDto?> GetMyWalletAsync(ClaimsPrincipal user);
        Task<WalletDto?> GetWalletByIdAsync(int id);
        Task<bool> CreateWalletAsync(ClaimsPrincipal user, WalletCreateUpdateDto dto);
        Task<bool> UpdateWalletAsync(int id, WalletCreateUpdateDto dto);
        Task<bool> DeleteWalletAsync(int id);
    }
}
