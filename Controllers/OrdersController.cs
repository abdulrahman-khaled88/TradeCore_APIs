using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TradeCore_APIs.DTOs.Orders;
using TradeCore_APIs.Services.Interfaces;

namespace TradeCore_APIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        /// <summary>
        /// Retrieves all orders.
        /// </summary>
        /// <returns>List of all orders.</returns>
        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _orderService.GetAllOrdersAsync();
            return Ok(orders);
        }

        /// <summary>
        /// Retrieves the authenticated user's own orders.
        /// </summary>
        /// <returns>List of user's orders.</returns>
        [HttpGet("my")]
        public async Task<IActionResult> GetMyOrders()
        {
            var orders = await _orderService.GetMyOrdersAsync(User);
            if (orders == null)
                return Unauthorized();

            return Ok(orders);
        }


        /// <summary>
        /// Retrieves a specific order by ID.
        /// </summary>
        /// <param name="id">The ID of the order to retrieve.</param>
        /// <returns>The order details, or 404 if not found.</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrder(int id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
                return NotFound("Order not found.");

            return Ok(order);
        }

        /// <summary>
        /// Creates a new order and automatically generates a trade.
        /// </summary>
        /// <param name="dto">Order creation data.</param>
        /// <returns>The created order details or validation errors.</returns>
        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOredrDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _orderService.CreateOrderAsync(User, dto);
            if (created == null)
                return BadRequest("User not found or invalid data.");

            return CreatedAtAction(nameof(GetOrder), new { id = created.AssetId }, created);
        }

        /// <summary>
        /// Deletes an order by ID.
        /// </summary>
        /// <param name="id">The ID of the order to delete.</param>
        /// <returns>No content if successful; 404 if not found.</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var deleted = await _orderService.DeleteOrderAsync(id);
            if (!deleted)
                return NotFound("Order not found.");

            return NoContent();
        }


    }
}
