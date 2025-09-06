using Xunit;
using Microsoft.EntityFrameworkCore;
using ApiController.Data;
using ApiController.Services;
using ApiController.Models;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Threading.Tasks;
using System.Linq;
using Task = ApiController.Models.Task;

namespace ApiController.Tests.Services
{
    public class TaskServiceTests
    {
        private AppDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public async System.Threading.Tasks.Task CreateAsync_ShouldAddTask()
        {
            // Arrange
            var dbContext = GetDbContext();
            var logger = new Mock<ILogger<TaskService>>().Object;
            var service = new TaskService(dbContext, logger);

            var task = new Task
            {
                Title = "Test Task",
                Description = "Unit Test Task"
            };

            // Act
            var created = await service.CreateAsync(task);
            var result = dbContext.Tasks.FirstOrDefault();

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Test Task", result.Title);
        }

        [Fact]
        public async System.Threading.Tasks.Task DeleteAsync_ShouldRemoveTask()
        {
            // Arrange
            var dbContext = GetDbContext();
            var logger = new Mock<ILogger<TaskService>>().Object;
            var service = new TaskService(dbContext, logger);

            var task = new ApiController.Models.Task { Title = "To Delete" };
            dbContext.Tasks.Add(task);
            await dbContext.SaveChangesAsync();

            // Act
            var success = await service.DeleteAsync(task.Id);

            // Assert
            Assert.True(success);
            Assert.Empty(dbContext.Tasks);
        }

    }
}
