using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TradeCore_APIs.DTOs.Wallets;
using TradeCore_APIs.Services.Interfaces;

namespace TradeCore_APIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class WalletsController : ControllerBase
    {
        private readonly IWalletService _walletService;

        public WalletsController(IWalletService walletService)
        {
            _walletService = walletService;
        }

        /// <summary>
        /// Gets the currently authenticated user's wallet.
        /// </summary>
        /// <returns>User's wallet; NotFound if no wallet exists.</returns>
        [HttpGet("my-wallet")]
        public async Task<ActionResult<WalletDto?>> GetMyWallet()
        {
            var wallet = await _walletService.GetMyWalletAsync(User);
            if (wallet == null)
            {
                return NotFound("Wallet not found.");
            }
            
            return Ok(wallet);
        }


        /// <summary>
        /// Gets a wallet by ID.
        /// </summary>
        /// <param name="id">Wallet ID.</param>
        /// <returns>Wallet data; NotFound if wallet does not exist.</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<WalletDto?>> GetWalletById(int id)
        {
            var wallet = await _walletService.GetWalletByIdAsync(id);
            if (wallet == null)
            {
                return NotFound("Wallet not found.");
            }
            return Ok(wallet);
        }


        /// <summary>
        /// Gets all wallets. Admin only.
        /// </summary>
        /// <returns>List of all wallets.</returns>
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<WalletDto?>>> GetAllWallets()
        {
            var wallets = await _walletService.GetAllWalletsAsync();
            return Ok(wallets);
        }


        /// <summary>
        /// Creates a new wallet. Admin only.
        /// </summary>
        /// <param name="dto">Wallet creation data.</param>
        /// <returns>Success message; BadRequest if creation fails.</returns>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> CreateWallet(WalletCreateUpdateDto dto)
        {
            var result = await _walletService.CreateWalletAsync(User, dto);
            if (!result)
            {
                return BadRequest("Failed to create wallet.");
            }
                
            return Ok("Wallet created successfully.");
        }


        /// <summary>
        /// Updates a wallet by ID.
        /// </summary>
        /// <param name="id">Wallet ID.</param>
        /// <param name="dto">Wallet update data.</param>
        /// <returns>Success message; NotFound if wallet does not exist.</returns>
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateWallet(int id, WalletCreateUpdateDto dto)
        {
            var result = await _walletService.UpdateWalletAsync(id, dto);
            if (!result) return NotFound("Wallet not found.");
            return Ok("Wallet updated successfully.");
        }

        /// <summary>
        /// Deletes a wallet by ID. Admin only.
        /// </summary>
        /// <param name="id">Wallet ID.</param>
        /// <returns>Success message; NotFound if wallet does not exist.</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> DeleteWallet(int id)
        {
            var result = await _walletService.DeleteWalletAsync(id);
            if (!result) return NotFound("Wallet not found.");
            return Ok("Wallet deleted successfully.");
        }


    }
}
