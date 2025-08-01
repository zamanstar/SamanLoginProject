using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Text.Json;

namespace SamanLoginProject.Server.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            //catch (NotFoundException ex)
            //{
            //    _logger.LogWarning(ex, "Not Found");
            //    context.Response.StatusCode = 404;
            //    await context.Response.WriteAsJsonAsync(new { message = ex.Message });
            //}
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Validation failed");
                context.Response.StatusCode = 400;
                await context.Response.WriteAsJsonAsync(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception");
                context.Response.StatusCode = 500;
                await context.Response.WriteAsJsonAsync(new { message = "خطای مدیریت نشده" });
            }
        }
    }

}
