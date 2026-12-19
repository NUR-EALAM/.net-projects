using Microsoft.AspNetCore.Mvc;
using Tier_X_App.BLL.DTOs;
using Tier_X_App.BLL.Services;
using Tier_X_App.Guard;

namespace Tier_X_App.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            try
            {
                var user = await _userService.Register(dto);
                HttpContext.Session.SetString("UserId", user.id.ToString());
                HttpContext.Session.SetString("UserEmail", user.email);
                HttpContext.Session.SetString("UserRole", user.role);
                return Ok(user);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _userService.Login(dto);
            if (user == null)
            {
                return Unauthorized(new { message = "Invalid email or password." });
            }

            HttpContext.Session.SetString("UserId", user.id.ToString());
            HttpContext.Session.SetString("UserEmail", user.email);
            HttpContext.Session.SetString("UserRole", user.role);
            return Ok(user);
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return Ok(new { message = "Logged out successfully." });
        }

        [SessionAuthorizer("Admin")]
        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _userService.GetUsers();
            return Ok(users);
        }
    }
}