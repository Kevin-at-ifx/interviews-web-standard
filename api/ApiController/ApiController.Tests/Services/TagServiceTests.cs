using Xunit;
using Microsoft.EntityFrameworkCore;
using ApiController.Data;
using ApiController.Services;
using ApiController.Models;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;
using System.Linq;

namespace ApiController.Tests.Services
{
    public class TagServiceTests
    {
        private AppDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public async System.Threading.Tasks.Task CreateAsync_ShouldAddTag()
        {
            var dbContext = GetDbContext();
            var service = new TagService(dbContext);

            var tag = new Tag { Name = "Urgent" };
            var created = await service.CreateAsync(tag);

            Assert.NotNull(created);
            Assert.Equal("Urgent", created.Name);
            Assert.Single(dbContext.Tags);
        }
    }
}
