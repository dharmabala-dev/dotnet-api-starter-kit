using APIStarterX.Models;
using APIStarterX.Services;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using System.Net;
using System.Text.Json;

namespace APIStarterX.Middlewares
{
    public class ExceptionHandlingMiddleware : IMiddleware
    {
        private readonly IAuditService _auditService;
        public ExceptionHandlingMiddleware(IAuditService auditService)
        {
            _auditService = auditService;
        }

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            try
            {
                await next(context);
                await constructAuditLogs(context);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex);

                var problem = GetProblemDetails(ex);

                context.Response.StatusCode = (int)problem.Status;
                context.Response.ContentType = "application/json";

                string json = JsonSerializer.Serialize(problem);
                await context.Response.WriteAsync(json);
                await constructAuditLogs(context, ex);
            }
        }

        private static ProblemDetails GetProblemDetails(Exception exception)
        {
            var statusCode = exception switch
            {
                UnauthorizedAccessException => exception.Message == "Insufficient permissions" ? HttpStatusCode.Forbidden : HttpStatusCode.Unauthorized,
                ArgumentException => HttpStatusCode.BadRequest,
                KeyNotFoundException => HttpStatusCode.NotFound,
                _ => HttpStatusCode.InternalServerError
            };

            var title = exception switch
            {
                UnauthorizedAccessException => exception.Message == "Insufficient permissions" ? "Forbidden" : "Unauthorized",
                ArgumentException => "Bad Request",
                KeyNotFoundException => "Not Found",
                _ => "Internal Server Error"
            };

            return new ProblemDetails
            {
                Status = (int)statusCode,
                Title = title,
                Type = exception.GetType().Name,
                Detail = exception.Message
            };
        }

        private async Task constructAuditLogs(HttpContext context, Exception ex = null)
        {
            var requestInfo = new RequestInfo
            {
                Method = context.Request.Method,
                Path = context.Request.Path,
                Query = context.Request.QueryString.ToString()
            };
            var responseInfo = new ResponseInfo
            {
                StatusCode = context.Response.StatusCode,
                Message = ex?.Message
            };
            var user_id = context.User.Claims.FirstOrDefault(claim => claim.Type == "User_id")?.Value;
            var auditLog = new AuditLogModel
            {
                UserId = int.TryParse(user_id, out var id) ? id : null,
                RequestInfo = requestInfo,
                ResponseInfo = responseInfo,
                CreatedAt = DateTime.UtcNow,
            };
            var auditresponse = await _auditService.CreateLogAsync(auditLog);
        }
    }
}
