using System.Security.Claims;
using TradeCore_APIs.DTOs.Orders;
using TradeCore_APIs.Entities;

namespace TradeCore_APIs.Services.Interfaces
{
    public interface IOrderService
    {
        Task<IEnumerable<OrderDto>> GetAllOrdersAsync();
        Task<IEnumerable<OrderDto>> GetMyOrdersAsync(ClaimsPrincipal user);
        Task<OrderDto> GetOrderByIdAsync(int id);
        Task<CreateOredrDto> CreateOrderAsync(ClaimsPrincipal user, CreateOredrDto dto);
        Task<bool> DeleteOrderAsync(int id);
    }
}
