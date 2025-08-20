using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TradeCore_APIs.Data;
using TradeCore_APIs.DTOs.Auth;
using TradeCore_APIs.Entities;
using TradeCore_APIs.Services.Interfaces;

namespace TradeCore_APIs.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly TradeCoreDbContext _db;
        private readonly IConfiguration _config;

        public AuthService(TradeCoreDbContext db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }

        public async Task<string> LoginAsync(LoginDto dto)
        {
            var user = await _db.Users
                .FirstOrDefaultAsync(u => u.Username == dto.Username);

            if (user == null || !VerifyPassword(dto.Password, user.PasswordHash))
            {
                return null;
            }

            return await GenerateJwtTokenAsync(user);
        }

        private bool VerifyPassword(string password, string storedHash)
        {
            var key = Encoding.UTF8.GetBytes(_config["PasswordHashKey"]); // same fixed key
            using var hmac = new HMACSHA512(key);
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hash) == storedHash;
        }

        private string HashPassword(string password)
        {
            var key = Encoding.UTF8.GetBytes(_config["PasswordHashKey"]);
            using var hmac = new HMACSHA512(key);
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hash);
        }

        private async Task<string> GenerateJwtTokenAsync(User user)
        {
            // Create claims - include user id, username, and role
            var claims = new[]
            {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Name, user.Username),
        new Claim(ClaimTypes.Role, user.Role ?? "Trader")  // default role fallback
            
            };

            // Get key from config
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // Create token
            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: creds);

            // Return serialized token string
            return await Task.FromResult(new JwtSecurityTokenHandler().WriteToken(token));
        }

        public async Task<bool> RegisterAsync(RegisterDto dto)
        {
            bool userExists = await _db.Users.AnyAsync(u => u.Username == dto.Username || u.Email == dto.Email);

            if (userExists)
            {
                return false;
            }

            var passwordHash = HashPassword(dto.Password);


            // Create user
            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                PasswordHash = passwordHash
            };

            
            _db.Users.Add(user);
            await _db.SaveChangesAsync(); 

            // Create wallet for this user
            var wallet = new Wallet
            {
                UserId = user.Id,
                Currency = "USD",
                Balance = 0,
            };

            _db.Wallets.Add(wallet);
            await _db.SaveChangesAsync();




            return true;

        }

        


    }
}
