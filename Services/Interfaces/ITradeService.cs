using System.Security.Claims;
using TradeCore_APIs.DTOs.Trades;

namespace TradeCore_APIs.Services.Interfaces
{
    public interface ITradeService
    {
        Task<IEnumerable<TradeDto>> GetAllTradesAsync();
        Task<IEnumerable<TradeDto>> GetUserTradesAsync(ClaimsPrincipal user);
        Task<TradeDto?> GetTradeByIdAsync(int id);
    }
}
