using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Tier_X_App.Guard
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class SessionAuthorizer : ActionFilterAttribute
    {
        private readonly string? _requiredRole;

        public SessionAuthorizer(string? requiredRole = null)
        {
            _requiredRole = requiredRole;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var email = context.HttpContext.Session.GetString("UserEmail");
            var role = context.HttpContext.Session.GetString("UserRole");

            if (string.IsNullOrEmpty(email))
            {
                context.Result = new JsonResult(new { message = "Unauthorized: Active session required." })
                {
                    StatusCode = StatusCodes.Status401Unauthorized
                };
                return;
            }

            if (!string.IsNullOrEmpty(_requiredRole) &&
                !string.Equals(role, _requiredRole, StringComparison.OrdinalIgnoreCase))
            {
                context.Result = new JsonResult(new { message = "Forbidden: Insufficient role in session." })
                {
                    StatusCode = StatusCodes.Status403Forbidden
                };
            }
        }
    }
}