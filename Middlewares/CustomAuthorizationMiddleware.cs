using APIStarterX.Models;
using APIStarterX.Services;
using System.Text.RegularExpressions;

namespace APIStarterX.Middlewares
{
    public class CustomAuthorizationMiddleware : IMiddleware
    {
        private readonly IDeveloperService _developerService;
        public CustomAuthorizationMiddleware(IDeveloperService developerService)
        {
            _developerService = developerService;
        }
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            try
            {
                await checkUserPermissions(context);
                await next(context);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private async Task checkUserPermissions(HttpContext context)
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
            if (user != null)
            {
                var routeUserId = int.TryParse($"{context.Request.RouteValues["user_id"]}", out var routeId) ? routeId : 0;
                var queryUserId = int.TryParse($"{context.Request.Query["user_id"]}", out var queryId) ? queryId : 0;

                if (!(context.User.Claims.FirstOrDefault(claim => claim.Type == "Role")?.Value == "Admin") && !(user.Id == routeUserId || user.Id == queryUserId) && !isAuthRequest && context.Request.Path.ToString().StartsWith("/api/v2/"))
                {
                    throw new UnauthorizedAccessException("Insufficient permissions");
                }
            }
            else if (!isAuthRequest)
            {
                throw new UnauthorizedAccessException("Invalid access token");
            }
        }
    }
}
