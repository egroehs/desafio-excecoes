using System.Net;
using System.Security;
using System.Text.Json;

namespace desafio_exceções.Middlewares
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception e)
            {
                await HandleExceptionsAsync(context, e);
            }
        }

        private static Task HandleExceptionsAsync(HttpContext context, Exception e)
        {
            HttpStatusCode statusCode = e switch
            {
                ArgumentNullException or ArgumentException => HttpStatusCode.BadRequest,
                DirectoryNotFoundException or FileNotFoundException => HttpStatusCode.NotFound,
                IOException => HttpStatusCode.Conflict,
                PathTooLongException or UnauthorizedAccessException or NotImplementedException or SecurityException =>
                HttpStatusCode.InternalServerError,
                _ => HttpStatusCode.InternalServerError,

            };

            var response = new
            {
                error = e.Message,
                statusCode = (int)statusCode,
            };

            var payload = JsonSerializer.Serialize(response);

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;

            return context.Response.WriteAsync(payload);
        }

    }
}
