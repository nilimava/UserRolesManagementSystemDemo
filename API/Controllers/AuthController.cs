using DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;

        public AuthController(IUserService userService)
        {
            _userService = userService;
        }

        // --------------------------
        // 1️ Register User
        // --------------------------
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterUserDto dto)
        {
            // No try-catch here: global exception middleware handles logging/errors
            await _userService.RegisterAsync(dto);
            return Ok(new { message = "User registered successfully" });
        }

        // --------------------------
        // 2️ Login User
        // --------------------------
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            // No try-catch here: global exception middleware handles logging/errors
            string token = await _userService.LoginAsync(dto);
            return Ok(new { token });
        }

        // --------------------------
        // 3️ Get All Users (example: role-based)
        // --------------------------
        [HttpGet("users")]
        // Only Admin can fetch all users
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(users);
        }
    }
}
