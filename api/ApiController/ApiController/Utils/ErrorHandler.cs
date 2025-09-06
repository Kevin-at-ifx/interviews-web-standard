using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace ApiController.Utils
{
    public static class ErrorHandler
    {
        public static IActionResult Handle(Exception ex)
        {
            HttpStatusCode statusCode;
            string message;

            switch (ex)
            {
                case KeyNotFoundException:
                    statusCode = HttpStatusCode.NotFound;
                    message = ex.Message;
                    break;

                case ArgumentException:
                    statusCode = HttpStatusCode.BadRequest;
                    message = ex.Message;
                    break;

                default:
                    statusCode = HttpStatusCode.InternalServerError;
                    message = "An unexpected error occurred.";
                    break;
            }

            return new ObjectResult(new
            {
                error = message,
                statusCode = (int)statusCode
            })
            {
                StatusCode = (int)statusCode
            };
        }
    }
}
