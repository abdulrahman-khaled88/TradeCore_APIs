using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TradeCore_APIs.DTOs;
using Microsoft.AspNetCore.Authorization;
using TradeCore_APIs.Services.Interfaces;
using TradeCore_APIs.DTOs.Auth;
namespace TradeCore_APIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// Logs in a user and returns a JWT token.
        /// </summary>
        /// <param name="dto">Login credentials (username/email and password).</param>
        /// <returns>JWT token if login is successful; Unauthorized otherwise.</returns>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var token = await _authService.LoginAsync(dto);

            if (token == null)
            {
                return Unauthorized("Invalid credentials.");
            }

            return Ok(new { token });
        }
        /// <summary>
        /// Registers a new user.
        /// </summary>
        /// <param name="dto">User registration data.</param>
        /// <returns>Success message if registration succeeds; BadRequest if username/email exists.</returns>
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _authService.RegisterAsync(dto);

            if (!result)
            {
                return BadRequest("Username or email already exists.");
            }

            return Ok("User registered successfully.");

        }



    }
}
