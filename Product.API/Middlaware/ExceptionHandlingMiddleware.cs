using FluentValidation;
using Product.API.DTOs.Responses;
using Product.Application.Exceptions;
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
                        ex.Message));
            }
            catch (NotFoundException ex)
            {
                context.Response.StatusCode =
                    StatusCodes.Status404NotFound;

                await context.Response.WriteAsJsonAsync(
                    new ErrorResponse(
                        StatusCodes.Status404NotFound,
                        ex.Message));
            }
            catch (ArgumentException ex)
            {
                context.Response.StatusCode =
                    StatusCodes.Status400BadRequest;

                await context.Response.WriteAsJsonAsync(
                    new ErrorResponse(
                        StatusCodes.Status400BadRequest,
                        ex.Message));
            }
            catch (ValidationException ex)
            {
                context.Response.StatusCode =
                    StatusCodes.Status400BadRequest;

                var message = string.Join(
                    " ",
                    ex.Errors.Select(error => error.ErrorMessage));

                await context.Response.WriteAsJsonAsync(
                    new ErrorResponse(
                        StatusCodes.Status400BadRequest,
                        message));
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
