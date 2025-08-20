using System.Security.Claims;
using TradeCore_APIs.DTOs.Users;
using TradeCore_APIs.Entities;

namespace TradeCore_APIs.Services.Interfaces
{
    public interface IUserService
    {
        Task<UserDto?> GetCurrentUserAsync(ClaimsPrincipal userPrincipal);
        Task<IEnumerable<UserDto>> GetAllUsersAsync();
        Task<UserDto?> GetByIdAsync(int id);

        Task<bool> DeleteUserAsync(int id);

        Task<bool> UpdateUserAsync(int id, UpdateUserDto dto);
    }
}
