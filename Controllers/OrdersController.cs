using Microsoft.AspNetCore.Mvc;
using Tier_X_App.BLL.DTOs;
using Tier_X_App.BLL.Services;
using Tier_X_App.Guard;

namespace Tier_X_App.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IStoreService _storeService;

        public OrdersController(IStoreService storeService)
        {
            _storeService = storeService;
        }

        [SessionAuthorizer]
        [HttpGet("my")]
        public async Task<IActionResult> GetMyOrders()
        {
            var userIdRaw = HttpContext.Session.GetString("UserId");
            if (!Guid.TryParse(userIdRaw, out var userId))
            {
                return Unauthorized(new { message = "User session not found." });
            }

            var orders = await _storeService.GetMyOrders(userId);
            return Ok(orders);
        }

        [SessionAuthorizer]
        [HttpPost]
        public async Task<IActionResult> PlaceOrder(OrderCreateDto dto)
        {
            var userIdRaw = HttpContext.Session.GetString("UserId");
            if (!Guid.TryParse(userIdRaw, out var userId))
            {
                return Unauthorized(new { message = "User session not found." });
            }

            try
            {
                var order = await _storeService.PlaceOrder(userId, dto);
                return CreatedAtAction(nameof(GetMyOrders), new { id = order.id }, order);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}