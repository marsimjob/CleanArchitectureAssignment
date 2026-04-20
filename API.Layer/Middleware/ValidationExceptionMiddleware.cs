using FluentValidation;
namespace API.Layer.Middleware
{

    // Use to intercept validation exceptions thrown by FluentValidation and return a structured error response to the client (HTTP 400 Bad Request).
    public class ValidationExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ValidationExceptionMiddleware(RequestDelegate next)
        {
            // Store the next middleware in the pipeline
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                // Call the next middleware in the pipeline and await its completion
                await _next(context);
            }
            catch (ValidationException ex)
            {
                // If a ValidationException is caught, set the response status code to 400 and return a JSON response with the validation errors
                context.Response.StatusCode = 400;
                context.Response.ContentType = "application/json";

                // HEre we breakd down the error, take the name and message from the exception and return to client
                var errors = ex.Errors.Select(e => new
                {
                    Field = e.PropertyName,
                    Message = e.ErrorMessage
                });

                await context.Response.WriteAsJsonAsync(new { Errors = errors });
            }
        }
    }
}
