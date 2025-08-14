using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using System;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;

namespace ApiStarterX.Middlewares
{
    public class ExceptionHandlingMiddleware : IMiddleware
    {
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unhandled exception");

                var (status, title) = ex switch
                {
                    UnauthorizedAccessException u => (u.Message == "Unauthorized" ? HttpStatusCode.Unauthorized : HttpStatusCode.Forbidden, u.Message),
                    ArgumentException => (HttpStatusCode.BadRequest, "Bad Request"),
                    KeyNotFoundException => (HttpStatusCode.NotFound, "Not Found"),
                    _ => (HttpStatusCode.InternalServerError, "Internal Server Error")
                };

                context.Response.StatusCode = (int)status;
                context.Response.ContentType = "application/json";

                var problem = new ProblemDetails
                {
                    Status = (int)status,
                    Title = title,
                    Detail = ex.Message,
                    Type = ex.GetType().Name
                };

                var json = JsonSerializer.Serialize(problem);
                await context.Response.WriteAsync(json);
            }
        }
    }
}
