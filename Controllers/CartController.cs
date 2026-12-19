using Microsoft.AspNetCore.Mvc;
using Tier_X_App.BLL.DTOs;
using Tier_X_App.BLL.Services;
using Tier_X_App.Guard;

namespace Tier_X_App.Controllers;

[ApiController]
[SessionAuthorizer]
[Route("api/customers/{customerId:guid}/cart")]
public class CartController(ICartService service, ICustomerService customers) : ControllerBase
{
    private async Task<IActionResult?> AuthorizeCustomer(Guid customerId)
    {
        var role = HttpContext.Session.GetString("UserRole");
        if (string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase)) return null;
        if (!string.Equals(role, "Customer", StringComparison.OrdinalIgnoreCase)) return Forbid();

        var customer = await customers.GetById(customerId);
        if (customer is null) return NotFound(new { message = "Customer not found." });

        var email = HttpContext.Session.GetString("UserEmail");
        return string.Equals(email, customer.email, StringComparison.OrdinalIgnoreCase)
            ? null
            : Forbid();
    }

    [HttpGet]
    public async Task<IActionResult> Get(Guid customerId)
    {
        var accessResult = await AuthorizeCustomer(customerId);
        if (accessResult is not null) return accessResult;
        try { return Ok(await service.Get(customerId)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }

    [HttpPost("{productId:guid}")]
    public async Task<IActionResult> Add(Guid customerId, Guid productId, CartQuantityDto dto)
    {
        var accessResult = await AuthorizeCustomer(customerId);
        if (accessResult is not null) return accessResult;
        try { return Ok(await service.Add(customerId, productId, dto.quantity)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPut("{productId:guid}")]
    public async Task<IActionResult> Update(Guid customerId, Guid productId, CartQuantityDto dto)
    {
        var accessResult = await AuthorizeCustomer(customerId);
        if (accessResult is not null) return accessResult;
        try { return Ok(await service.Update(customerId, productId, dto.quantity)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpDelete("{productId:guid}")]
    public async Task<IActionResult> Delete(Guid customerId, Guid productId)
    {
        var accessResult = await AuthorizeCustomer(customerId);
        if (accessResult is not null) return accessResult;
        try { await service.Delete(customerId, productId); return NoContent(); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }
}
