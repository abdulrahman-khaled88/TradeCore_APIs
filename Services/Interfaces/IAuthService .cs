using System.Security.Claims;
using TradeCore_APIs.DTOs.Auth;
using TradeCore_APIs.Entities;

namespace TradeCore_APIs.Services.Interfaces
{
    public interface IAuthService
    {
        Task<string> LoginAsync(LoginDto dto);

        Task<bool> RegisterAsync(RegisterDto dto);

        


    }
}
