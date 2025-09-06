using Xunit;
using ApiController.Utils.Middleware;
using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

namespace ApiController.Tests.Utils
{
    public class ExceptionHandlingMiddlewareTests
    {
        [Fact]
        public async Task InvokeAsync_WhenNoException_ShouldCallNextMiddleware()
        {
            // Arrange
            var context = new DefaultHttpContext();
            var wasCalled = false;

            RequestDelegate next = (ctx) =>
            {
                wasCalled = true;
                return Task.CompletedTask;
            };

            var middleware = new ExceptionHandlingMiddleware(next);

            // Act
            await middleware.InvokeAsync(context);

            // Assert
            Assert.True(wasCalled);
            Assert.Equal(200, context.Response.StatusCode); // 默认是 200
        }

        [Fact]
        public async Task InvokeAsync_WhenExceptionThrown_ShouldReturnErrorResponse()
        {
            // Arrange
            var context = new DefaultHttpContext();
            context.Response.Body = new MemoryStream(); // 捕获响应 body

            RequestDelegate next = (ctx) =>
            {
                throw new KeyNotFoundException("Item not found");
            };

            var middleware = new ExceptionHandlingMiddleware(next);

            // Act
            await middleware.InvokeAsync(context);

            // Assert
            Assert.Equal(404, context.Response.StatusCode); // KeyNotFound → 404

            context.Response.Body.Seek(0, SeekOrigin.Begin);
            using var reader = new StreamReader(context.Response.Body);
            var body = await reader.ReadToEndAsync();

            var json = JsonSerializer.Deserialize<JsonElement>(body);
            Assert.Equal("Item not found", json.GetProperty("error").GetString());
            Assert.Equal(404, json.GetProperty("statusCode").GetInt32());
        }

        [Fact]
        public async Task InvokeAsync_WhenUnexpectedExceptionThrown_ShouldReturnInternalServerError()
        {
            // Arrange
            var context = new DefaultHttpContext();
            context.Response.Body = new MemoryStream();

            RequestDelegate next = (ctx) =>
            {
                throw new Exception("Unexpected");
            };

            var middleware = new ExceptionHandlingMiddleware(next);

            // Act
            await middleware.InvokeAsync(context);

            // Assert
            Assert.Equal(500, context.Response.StatusCode);

            context.Response.Body.Seek(0, SeekOrigin.Begin);
            using var reader = new StreamReader(context.Response.Body);
            var body = await reader.ReadToEndAsync();

            var json = JsonSerializer.Deserialize<JsonElement>(body);
            Assert.Equal("An unexpected error occurred.", json.GetProperty("error").GetString());
            Assert.Equal(500, json.GetProperty("statusCode").GetInt32());
        }
    }
}
