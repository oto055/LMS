using System.Net;

namespace LMS_Proj.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        public GlobalExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                context.Response.ContentType = "application/json";

                if (ex is ArgumentException || ex is InvalidOperationException)
                {
                    context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                }
                else if (ex is KeyNotFoundException)
                {
                    context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                }
                else
                {
                    context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                }
    
                await context.Response.WriteAsJsonAsync(new { Error = ex.Message });
            }

        }

    }
}
