using Core.Exceptions;
using Domain.Exceptions;
using Infrastructure.Identity;
using System.Net;
using System.Text.Json;

namespace TodoListLegend.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        // khai báo là middleware nên phải có phương thức InvokeAsync để xử lý request
        // tức là khi có request đến thì sẽ đi qua middleware này trước, nếu có lỗi thì sẽ được bắt ở đây và trả về response lỗi cho client
        // chạy xong middleware này thì sẽ đi tiếp đến các middleware khác hoặc controller để xử lý request
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception");
                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var statusCode = exception switch
            {
                NotFoundException => HttpStatusCode.NotFound,
                UserNotFoundException => HttpStatusCode.NotFound,
                KeyNotFoundException => HttpStatusCode.NotFound,
                DuplicateException => HttpStatusCode.Conflict,
                ExistingException => HttpStatusCode.Conflict,
                ExceedException => HttpStatusCode.BadRequest,
                ArgumentException => HttpStatusCode.BadRequest,
                UnauthorizedAccessException => HttpStatusCode.Unauthorized,
                _ => HttpStatusCode.InternalServerError
            };

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;

            var response = new
            {
                success = false,
                message = exception.Message,
                statusCode = (int)statusCode
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}
