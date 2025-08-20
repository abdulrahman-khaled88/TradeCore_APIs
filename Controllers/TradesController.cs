using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TradeCore_APIs.Entities;
using TradeCore_APIs.Services.Interfaces;

namespace TradeCore_APIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TradesController : ControllerBase
    {
        private readonly ITradeService _tradeService;

        public TradesController(ITradeService tradeService)
        {
            _tradeService = tradeService;
        }


        /// <summary>
        /// Gets all trades for the currently authenticated user.
        /// </summary>
        /// <returns>List of trades belonging to the logged-in user.</returns>
        /// <response code="200">Returns the list of trades.</response>
        [HttpGet("my")]
        public async Task<IActionResult> GetMyTrades()
        {
            var trades = await _tradeService.GetUserTradesAsync(User);

            if (trades == null)
            {
                return NotFound();
            }
            return Ok(trades);
        }

        /// <summary>
        /// Gets details of a specific trade by its ID.
        /// </summary>
        /// <param name="id">The trade ID.</param>
        /// <returns>Trade details if found.</returns>
        /// <response code="200">Returns the trade details.</response>
        /// <response code="404">If the trade is not found.</response>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTradeById(int id)
        {
            var trade = await _tradeService.GetTradeByIdAsync(id);
            if (trade == null)
                return NotFound(new { message = "Trade not found" });

            return Ok(trade);
        }

        /// <summary>
        /// Get all executed trades (Admin only).
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllTrades()
        {
            var trades = await _tradeService.GetAllTradesAsync();

            if (trades == null)
                return NotFound(new { message = "Trades not found" });

            return Ok(trades);
        }
    }
}
