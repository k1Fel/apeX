using api.Exceptions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace api.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                var (status, message) = ex switch
                {
                    NotFoundException => (StatusCodes.Status404NotFound, ex.Message),
                    BusinessRuleException => (StatusCodes.Status409Conflict, ex.Message),
                    UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, ex.Message),
                    DbUpdateException { InnerException: SqlException sql } when sql.Number is 2601 or 2627
                        => (StatusCodes.Status409Conflict, "Запис з такими унікальними даними вже існує"),
                    DbUpdateException { InnerException: SqlException sql } when sql.Number == 547
                        => (StatusCodes.Status409Conflict, "Операція порушує обмеження цілісності БД"),
                    _ => (StatusCodes.Status500InternalServerError, "Внутрішня помилка сервера")
                };

                if (status == StatusCodes.Status500InternalServerError)
                    _logger.LogError(ex, "Unhandled exception");

                context.Response.StatusCode = status;
                await context.Response.WriteAsJsonAsync(new { message });
            }
        }
    }
}
