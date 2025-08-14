using ApiStarterX.Services;
using Microsoft.AspNetCore.Http;
using System;
using System.Linq;
using System.Security.Claims;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ApiStarterX.Middlewares
{
    public class CustomAccessManagementMiddleware : IMiddleware
    {
        private readonly IEventService _eventService;

        public CustomAccessManagementMiddleware(IEventService eventService)
        {
            _eventService = eventService;
        }

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            // Note: ExceptionHandlingMiddleware should wrap this in pipeline.
            await VerifyUserAccess(context);
            await next(context);
        }

        private async Task VerifyUserAccess(HttpContext context)
        {
            var path = context.Request.Path.Value?.ToLowerInvariant() ?? string.Empty;
            var method = context.Request.Method;

            // Allow open endpoints: swagger, static, health checks, auth endpoints
            if (path.StartsWith("/swagger") ||
                path.StartsWith("/api/auth") ||
                path.StartsWith("/health") ||
                path.StartsWith("/favicon"))
            {
                return;
            }

            // Public: GET /api/v1/events and GET /api/v1/events/{id}
            if (method == HttpMethods.Get && Regex.IsMatch(path, @"^/api/v1/event(s)?(/?\d*)?$"))
            {
                return;
            }

            // Create event: POST /api/v1/events -> Admin or Organizer
            if (method == HttpMethods.Post && Regex.IsMatch(path, @"^/api/v1/event(s)?/?$"))
            {
                EnsureAuthenticated(context);
                EnsureInRoles(context, "Admin", "Organizer");
                return;
            }
            // Update/Delete event: PUT or DELETE /api/v1/events/{id}
            if ((method == HttpMethods.Put || method == HttpMethods.Delete) &&
                Regex.IsMatch(path, @"^/api/v1/event(s)?/\d+/?$"))
            {
                EnsureAuthenticated(context);

                // Admin can do anything
                if (context.User.IsInRole("Admin")) return;

                // Organizer: only if owner
                if (context.User.IsInRole("Organizer"))
                {
                    var id = ExtractIdFromPath(path);
                    if (id <= 0) throw new UnauthorizedAccessException("Unauthorized");

                    var ev = await _eventService.GetByIdAsync(id);
                    if (ev == null) throw new KeyNotFoundException("Event not found");

                    var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                    if (!int.TryParse(userIdClaim, out var uid)) throw new UnauthorizedAccessException("Unauthorized");

                    if (ev.CreatedByUserId == uid) return;

                    throw new UnauthorizedAccessException("Insufficient permissions");
                }

                throw new UnauthorizedAccessException("Insufficient permissions");
            }

            // Register for event: POST /api/v1/events/{id}/register -> User only
            if (method == HttpMethods.Post && Regex.IsMatch(path, @"^/api/v1/events/\d+/register/?$"))
            {
                EnsureAuthenticated(context);
                if (!context.User.IsInRole("User"))
                    throw new UnauthorizedAccessException("Insufficient permissions");
                return;
            }

            // Default: any other /api/* endpoint requires authentication
            if (path.StartsWith("/api/"))
            {
                EnsureAuthenticated(context);
            }
        }

        private void EnsureAuthenticated(HttpContext context)
        {
            if (context.User?.Identity?.IsAuthenticated != true)
                throw new UnauthorizedAccessException("Unauthorized");
        }

        private void EnsureInRoles(HttpContext context, params string[] roles)
        {
            foreach (var r in roles)
                if (context.User.IsInRole(r)) return;

            throw new UnauthorizedAccessException("Insufficient permissions");
        }

        private int ExtractIdFromPath(string path)
        {
            var parts = path.TrimEnd('/').Split('/');
            // last segment is id for /api/v1/events/{id}
            if (parts.Length == 0) return 0;
            var last = parts.Last();
            return int.TryParse(last, out var id) ? id : 0;
        }
    }
}
