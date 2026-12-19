using Microsoft.AspNetCore.Mvc;
using Tier_X_App.BLL.DTOs;
using Tier_X_App.BLL.Services;
using Tier_X_App.Guard;

namespace Tier_X_App.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IStoreService _storeService;

        public ProductsController(IStoreService storeService)
        {
            _storeService = storeService;
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _storeService.GetProducts();
            return Ok(products);
        }

        [SessionAuthorizer("Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateProduct(ProductCreateDto dto)
        {
            var userIdRaw = HttpContext.Session.GetString("UserId");
            if (!Guid.TryParse(userIdRaw, out var userId))
            {
                return Unauthorized(new { message = "User session not found." });
            }

            var created = await _storeService.CreateProduct(userId, dto);
            return CreatedAtAction(nameof(GetProducts), new { id = created.id }, created);
        }
    }
}