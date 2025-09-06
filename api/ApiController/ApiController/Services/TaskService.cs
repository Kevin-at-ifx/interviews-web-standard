using ApiController.Data;
using ApiController.Models;
using ApiController.Models.Dtos;
using Microsoft.EntityFrameworkCore;


namespace ApiController.Services
{
    public class TaskService : ITaskService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<TaskService> _logger;

        public TaskService(AppDbContext context, ILogger<TaskService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<TaskDto>> GetAllAsync()
        {
            _logger.LogDebug("Fetching all tasks with tags from database.");

            return await _context.Tasks
                .Select(t => new TaskDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    Tags = t.TaskTags.Select(tt => new TagDto
                    {
                        Id = tt.Tag.Id,
                        Name = tt.Tag.Name
                    }).ToList()
                })
                .ToListAsync();
        }

        public async Task<TaskDto?> GetByIdAsync(Guid id)
        {
            return await _context.Tasks
                .Where(t => t.Id == id)
                .Select(t => new TaskDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    Tags = t.TaskTags.Select(tt => new TagDto
                    {
                        Id = tt.Tag.Id,
                        Name = tt.Tag.Name
                    }).ToList()
                })
                .FirstOrDefaultAsync();
        }


        public async Task<ApiController.Models.Task> CreateAsync(ApiController.Models.Task task)
        {
            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
            return task;
        }

        public async Task<bool> UpdateAsync(Guid id, ApiController.Models.Task task)
        {
            var existingTask = await _context.Tasks.FindAsync(id);
            if (existingTask == null) return false;

            existingTask.Title = task.Title;
            existingTask.Description = task.Description;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null) return false;

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AssociateTagsAsync(Guid taskId, IEnumerable<Guid> tagIds)
        {
            var task = await _context.Tasks
                .Include(t => t.TaskTags)
                .FirstOrDefaultAsync(t => t.Id == taskId);

            if (task == null) return false;

            var validTags = await _context.Tags
                .Where(t => tagIds.Contains(t.Id))
                .Select(t => t.Id)
                .ToListAsync();

            if (!validTags.Any()) return false;

            task.TaskTags = task.TaskTags
                .Where(tt => validTags.Contains(tt.TagId))
                .ToList();

            var existingTagIds = task.TaskTags.Select(tt => tt.TagId).ToHashSet();

            foreach (var tagId in validTags)
            {
                if (!existingTagIds.Contains(tagId))
                {
                    task.TaskTags.Add(new TaskTag { TaskId = taskId, TagId = tagId });
                }
            }

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
