using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TradeCore_APIs.DTOs.Users;
using TradeCore_APIs.Entities;
using TradeCore_APIs.Services.Implementations;
using TradeCore_APIs.Services.Interfaces;

namespace TradeCore_APIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        /// <summary>
        /// Gets the currently authenticated user's info.
        /// </summary>
        /// <returns>User data; Unauthorized if user is not authenticated.</returns>
        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> GetCurrentUser()
        {
            var userDto = await _userService.GetCurrentUserAsync(User);
            if (userDto == null)
                return Unauthorized();

            return Ok(userDto);
        }


        /// <summary>
        /// Gets all users. Admin only.
        /// </summary>
        /// <returns>List of all users.</returns>
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetAll()
        {
            var users = await _userService.GetAllUsersAsync();

            return Ok(users);
        }


        /// <summary>
        /// Gets a user by ID.
        /// </summary>
        /// <param name="id">User ID.</param>
        /// <returns>User data; NotFound if the user does not exist.</returns>
        [HttpGet("{id:int}")]
        [Authorize]
        public async Task<IActionResult> GetUser(int id)
        {
            var user = await _userService.GetByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }
                

            return Ok(user);
        }


        /// <summary>
        /// Deletes a user by ID.
        /// </summary>
        /// <param name="id">User ID.</param>
        /// <returns>Success message; NotFound if user does not exist.</returns>
        [HttpDelete("{id:int}")]
        [Authorize]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var result = await _userService.DeleteUserAsync(id);
            if (!result)
            {
                return NotFound();
            }


            return Ok(new { message = "Deleted successfully" });
        }



        /// <summary>
        /// Updates a user. Admin only.
        /// </summary>
        /// <param name="id">User ID.</param>
        /// <param name="dto">Updated user data.</param>
        /// <returns>Success message; NotFound if user does not exist.</returns>
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserDto dto)
        {
            var updated = await _userService.UpdateUserAsync(id, dto);
            if (!updated)
            {
                return NotFound();
            }
                

            return Ok(new { message = "User updated successfully" });
        }
    }
}
