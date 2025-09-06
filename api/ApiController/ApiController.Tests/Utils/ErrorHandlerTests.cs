using Xunit;
using ApiController.Utils;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text.Json;

namespace ApiController.Tests.Utils
{
    public class ErrorHandlerTests
    {
        private static JsonElement ParseResult(ObjectResult result)
        {
            var json = JsonSerializer.Serialize(result.Value);
            return JsonSerializer.Deserialize<JsonElement>(json);
        }

        [Fact]
        public void Handle_KeyNotFoundException_ShouldReturnNotFound()
        {
            // Arrange
            var ex = new KeyNotFoundException("Item not found");

            // Act
            var result = ErrorHandler.Handle(ex) as ObjectResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal(404, result.StatusCode);

            var parsed = ParseResult(result);
            Assert.Equal("Item not found", parsed.GetProperty("error").GetString());
            Assert.Equal(404, parsed.GetProperty("statusCode").GetInt32());
        }

        [Fact]
        public void Handle_ArgumentException_ShouldReturnBadRequest()
        {
            // Arrange
            var ex = new ArgumentException("Invalid argument");

            // Act
            var result = ErrorHandler.Handle(ex) as ObjectResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal(400, result.StatusCode);

            var parsed = ParseResult(result);
            Assert.Equal("Invalid argument", parsed.GetProperty("error").GetString());
            Assert.Equal(400, parsed.GetProperty("statusCode").GetInt32());
        }

        [Fact]
        public void Handle_GenericException_ShouldReturnInternalServerError()
        {
            // Arrange
            var ex = new Exception("Some unexpected error");

            // Act
            var result = ErrorHandler.Handle(ex) as ObjectResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal(500, result.StatusCode);

            var parsed = ParseResult(result);
            Assert.Equal("An unexpected error occurred.", parsed.GetProperty("error").GetString());
            Assert.Equal(500, parsed.GetProperty("statusCode").GetInt32());
        }
    }
}
