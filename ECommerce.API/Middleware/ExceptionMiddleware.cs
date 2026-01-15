using ECommerce.Application.Exceptions;
using ECommerce.Application.Responses;
using System.Net;
using System.Text.Json;

namespace ECommerce.API.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch(Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            HttpStatusCode statusCode;
            string message;

            switch (ex)
            {
                case BadRequestException:
                    statusCode = HttpStatusCode.BadRequest; // 400
                    message = ex.Message;
                    break;

                case UnauthorizedException:
                    statusCode = HttpStatusCode.Unauthorized; // 401
                    message = ex.Message;
                    break;

                case NotFoundException:
                    statusCode = HttpStatusCode.NotFound; // 404
                    message = ex.Message;
                    break;

                case AlreadyExistsException:
                    statusCode = HttpStatusCode.Conflict; // 409
                    message = ex.Message;
                    break;

                default:
                    statusCode = HttpStatusCode.InternalServerError; // 500
                    message = ex.Message;
                    break;
            }

            var response = ApiResponse<string>.FailureResponse(message);

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(response)
            );
        }
    }
}
