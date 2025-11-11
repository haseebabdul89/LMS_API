using System.Net;
using System.Text.Json;
using static LibraryMS_API.Common.Enum.EnumRequestStatus;

namespace LibraryMS_API.Common.Middleware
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
                _logger.LogError(ex, "Unhandled exception for {Method} {Path}", context.Request.Method, context.Request.Path);
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            var response = context.Response;
            response.ContentType = "application/json";
            response.StatusCode = (int)HttpStatusCode.InternalServerError;

            var errorResponse = new ResultModel
            {
                Code = (int)RequestStatus.InternalServerError,
                //Message = "An error occurred while updating the password."
                Message = ex.Message, //Dev environment only
            };

            var json = JsonSerializer.Serialize(errorResponse);
            return response.WriteAsync(json);
        }
    }

}
