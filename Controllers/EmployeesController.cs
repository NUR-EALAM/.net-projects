using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tier_X_App.BLL.DTOs;
using Tier_X_App.BLL.Services;
using Tier_X_App.Guard;

namespace Tier_X_App.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly IUserService _userService;
        public EmployeesController(IUserService userService)
        {
            _userService = userService;

        }

        [SessionAuthorizer("Admin")]
        [HttpGet]
        public async Task<IActionResult>GetEmployees()
            =>Ok(await _userService.GetEmployees());
        [SessionAuthorizer("Admin")]
        [HttpPost]
        public async Task<IActionResult>CreateEmployee(CreateEmployeeDto dto)
        {
            try
            {
                var employee = await _userService.CreateEmployee(dto);
                return CreatedAtAction(nameof(GetEmployee), new { id = employee.id }, employee);

            }
            catch(InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });

            }
        }
        [SessionAuthorizer("Admin")]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteEmployee(Guid id)
        {
            return await _userService.DeleteEmployee(id)
                ?NoContent()
                : NotFound(new { message = "Employee not found." });
        }
        [SessionAuthorizer("Employee")]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetEmployee(Guid id)
        {
            if (!Guid.TryParse(HttpContext.Session.GetString("UserId"), out var currentUserId) || currentUserId != id)
                return Forbid();

            var employee = await _userService.GetEmployee(id);
            return employee == null
                ? NotFound(new {message = "Employee not found." })
                : Ok(employee);
        }
        [SessionAuthorizer("Employee")]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateEmployee(Guid id, UpdateEmployeeDto dto)
        {
            if (!Guid.TryParse(HttpContext.Session.GetString("UserId"), out var currentUserId) || currentUserId != id)
                return Forbid();
            try
            {
                var employee = await _userService.UpdateEmployee(id, dto);
                return employee == null
                    ? NotFound(new {message = "Employee not found"})
                    : Ok(employee);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }
    }
}
