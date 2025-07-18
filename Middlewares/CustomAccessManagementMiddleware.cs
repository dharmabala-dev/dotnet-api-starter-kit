using APIStarterX.Models;
using APIStarterX.Services;
using System.Text.RegularExpressions;

namespace APIStarterX.Middlewares
{
    public class CustomAccessManagementMiddleware : IMiddleware
    {
        private readonly IDeveloperService _developerService;
        public CustomAccessManagementMiddleware(IDeveloperService developerService)
        {
            _developerService = developerService;
        }
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            try
            {
                await verifyUserAccess(context);
                await next(context);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private async Task verifyUserAccess(HttpContext context)
        {
            string authEndpoint = @"^/api/v\d+/auth/token$";
            Regex authRegex = new Regex(authEndpoint, RegexOptions.IgnoreCase);
            bool isAuthRequest = authRegex.IsMatch(context.Request.Path.ToString()) && context.Request.Method == "POST";

            var userClaimId = context.User.Claims.FirstOrDefault(claim => claim.Type == "User_id")?.Value;
            DeveloperModel? user = null;
            if (int.TryParse(userClaimId, out var user_id))
            {
                user = await _developerService.GetDeveloperAsync(user_id);
            }
            if (context.Request.Path.ToString().StartsWith("/api/v2/") && !isAuthRequest)
            {
                if (user != null)
                {
                    var routeUserId = int.TryParse($"{context.Request.RouteValues["user_id"]}", out var routeId) ? routeId : 0;
                    var queryUserId = int.TryParse($"{context.Request.Query["user_id"]}", out var queryId) && !context.Request.Path.ToString().EndsWith("/audit/logs") ? queryId : 0;

                    if (user.Role.Trim().ToUpper() != "ADMIN" && user.Id != routeUserId && user.Id != queryUserId)
                    {
                        throw new UnauthorizedAccessException("Insufficient permissions");
                    }
                }
                else
                {
                    throw new UnauthorizedAccessException("Invalid access token");
                }
            }
        }
    }
}
