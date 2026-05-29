using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;

namespace Compliance_Hub.api.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IHostEnvironment _env;

        public GlobalExceptionMiddleware(RequestDelegate next, IHostEnvironment env)
        {
            _next = next;
            _env = env;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
                
                if (context.Response.StatusCode == (int)HttpStatusCode.Unauthorized && !context.Response.HasStarted)
                {
                    await HandleStatusCodeAsync(context, (int)HttpStatusCode.Unauthorized, "Authentication required.");
                }
                else if (context.Response.StatusCode == (int)HttpStatusCode.Forbidden && !context.Response.HasStarted)
                {
                    await HandleStatusCodeAsync(context, (int)HttpStatusCode.Forbidden, "You do not have permission.");
                }
                else if (context.Response.StatusCode == (int)HttpStatusCode.NotFound && !context.Response.HasStarted)
                {
                    await HandleStatusCodeAsync(context, (int)HttpStatusCode.NotFound, "Resource not found.");
                }
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex, _env);
            }
        }

        private static async Task HandleStatusCodeAsync(HttpContext context, int statusCode, string message)
        {
            context.Response.ContentType = "application/json";
            
            var response = new 
            {
                statusCode = statusCode,
                message = message
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception exception, IHostEnvironment env)
        {
            context.Response.ContentType = "application/json";

            var statusCode = (int)HttpStatusCode.InternalServerError;
            var message = "An unexpected error occurred.";

            var response = new
            {
                statusCode = statusCode,
                message = message,
                detail = env.IsDevelopment() ? exception.StackTrace : null
            };

            context.Response.StatusCode = statusCode;
            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}
