using Product.API.DTOs.Responses;
using Product.Domain.Exceptions;

namespace Product.API.Middlaware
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
            catch (DomainException ex) {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;

                await context.Response.WriteAsJsonAsync(
                    new ErrorResponse(
                        StatusCodes.Status400BadRequest,
                        ex.MesREMOVED_USERge));
            }
            catch (ArgumentException ex)
            {
                context.Response.StatusCode =
                    StatusCodes.Status400BadRequest;

                await context.Response.WriteAsJsonAsync(
                    new ErrorResponse(
                        StatusCodes.Status400BadRequest,
                        ex.MesREMOVED_USERge));
            }
            catch (Exception)
            {
                context.Response.StatusCode =
                    StatusCodes.Status500InternalServerError;

                await context.Response.WriteAsJsonAsync(
                    new ErrorResponse(
                        StatusCodes.Status500InternalServerError,
                        "An unexpected error occurred."));
            }
        }
    }
}
