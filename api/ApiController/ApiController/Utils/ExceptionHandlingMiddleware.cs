using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace ApiController.Utils.Middleware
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
            catch (Exception ex)
            {
                var result = ErrorHandler.Handle(ex) as ObjectResult;
                context.Response.StatusCode = result?.StatusCode ?? (int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = "application/json";
                if (result?.Value != null)
                {
                    await context.Response.WriteAsJsonAsync(result.Value);
                }
            }
        }
    }
}
