
using Microsoft.AspNetCore.Mvc;
using Serilog;
using System.Net;
using System.Text.Json;

namespace APIStarterX.Middlewares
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
                Log.Error(ex.Message, ex);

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
                UnauthorizedAccessException => HttpStatusCode.Unauthorized,
                ArgumentException => HttpStatusCode.BadRequest,
                KeyNotFoundException => HttpStatusCode.NotFound,
                _ => HttpStatusCode.InternalServerError
            };

            var title = exception switch
            {
                UnauthorizedAccessException => "Unauthorized",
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
