using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TradeCore_APIs.Data;
using TradeCore_APIs.DTOs.Users;
using TradeCore_APIs.Entities;
using TradeCore_APIs.Services.Interfaces;

namespace TradeCore_APIs.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly TradeCoreDbContext _db;

        public UserService(TradeCoreDbContext db)
        {
            _db = db;
        }

        public async Task<UserDto?> GetCurrentUserAsync(ClaimsPrincipal userPrincipal)
        {
            var userId = userPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return null;
            }

            var user = await _db.Users
                .AsNoTracking() 
                .FirstOrDefaultAsync(u => u.Id.ToString() == userId);

            if (user == null)
            {
                return null;
            }

            return new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                Status = user.Status,
                CreatedAt = user.CreatedAt
            };
        }


        public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
        {
            var users = await _db.Users
                            .AsNoTracking() // Read-only optimization
                            .Select(u => new UserDto
                            {
                                Id = u.Id,
                                Username = u.Username,
                                Email = u.Email,
                                Status = u.Status,
                                CreatedAt = u.CreatedAt
                            })
                            .ToListAsync();


            return users;
        }

        public async Task<UserDto?> GetByIdAsync(int id)
        {
            var user = await _db.Users
                .AsNoTracking()
                .Where(u => u.Id == id)
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    Username = u.Username,
                    Email = u.Email,
                    Status = u.Status,
                    CreatedAt = u.CreatedAt
                })
                .FirstOrDefaultAsync();

            return user;
        }


        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _db.Users.FindAsync(id);
            if (user == null)
            {
                return false;
            }
                

            _db.Users.Remove(user);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateUserAsync(int id, UpdateUserDto dto)
        {
            var user = await _db.Users.FindAsync(id);
            if (user == null)
            {
                return false;
            }
                

            user.Username = dto.Username;
            user.Email = dto.Email;
            user.Status = dto.Status;
            




            await _db.SaveChangesAsync();
            return true;
        }

    }
}
