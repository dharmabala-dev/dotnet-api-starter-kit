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
                Log.Error(ex, "An unhandled exception occurred");

                var problem = GetProblemDetails(ex);

                context.Response.StatusCode = (int)problem.Status;
                context.Response.ContentType = "application/json";

                string json = JsonSerializer.Serialize(problem);
                await context.Response.WriteAsync(json);
            }
        }

        private static ProblemDetails GetProblemDetails(Exception exception)
        {
            var statusCode = exception switch
            {
                UnauthorizedAccessException => HttpStatusCode.Forbidden,
                ArgumentException => HttpStatusCode.BadRequest,
                KeyNotFoundException => HttpStatusCode.NotFound,
                _ => HttpStatusCode.InternalServerError
            };

            var title = exception switch
            {
                UnauthorizedAccessException => "Forbidden",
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
    }
}
