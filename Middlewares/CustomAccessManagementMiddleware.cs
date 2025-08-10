using Microsoft.AspNetCore.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ApiStarterX.Middlewares
{
    public class CustomAccessManagementMiddleware : IMiddleware
    {
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            try
            {
                VerifyUserAccess(context);
                await next(context);
            }
            catch (UnauthorizedAccessException ex)
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsync(ex.Message);
            }
        }

        private void VerifyUserAccess(HttpContext context)
        {
            // Allow open access to Swagger and auth endpoints
            string path = context.Request.Path.ToString();
            if (path.StartsWith("/swagger") || path.Contains("/auth"))
                return;

            // Check authentication
            if (!context.User.Identity?.IsAuthenticated ?? true)
            {
                throw new UnauthorizedAccessException("User is not authenticated");
            }

            // If you want to restrict based on role:
            // Example: Only admins can create or delete events
            if ((context.Request.Method == "POST" || context.Request.Method == "DELETE") &&
                !context.User.IsInRole("Admin"))
            {
                throw new UnauthorizedAccessException("Insufficient permissions");
            }
        }
    }
}
