using ApiController.Data;
using ApiController.Models;
using ApiController.Models.Dtos;
using Microsoft.EntityFrameworkCore;

namespace ApiController.Services
{
    public class TagService : ITagService
    {
        private readonly AppDbContext _context;
        public TagService(AppDbContext context) => _context = context;

        public async Task<IEnumerable<TagDto>> GetAllAsync()
        {
            return await _context.Tags
                .Select(tag => new TagDto
                {
                    Id = tag.Id,
                    Name = tag.Name
                })
                .ToListAsync();
        }

        public async Task<TagDto?> GetByIdAsync(Guid id)
        {
            return await _context.Tags
                .Where(tag => tag.Id == id)
                .Select(tag => new TagDto
                {
                    Id = tag.Id,
                    Name = tag.Name
                })
                .FirstOrDefaultAsync();
        }

        public async Task<Tag> CreateAsync(Tag tag)
        {
            _context.Tags.Add(tag);
            await _context.SaveChangesAsync();
            return tag;
        }

        public async Task<bool> UpdateAsync(Guid id, Tag tag)
        {
            var existingTag = await _context.Tags.FindAsync(id);
            if (existingTag == null) return false;

            existingTag.Name = tag.Name;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var tag = await _context.Tags.FindAsync(id);
            if (tag == null) return false;

            _context.Tags.Remove(tag);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<TaskDto>> GetTasksForTagAsync(Guid tagId)
        {
            return await _context.TaskTags
                .Where(tt => tt.TagId == tagId)
                .Select(tt => new TaskDto
                {
                    Id = tt.Task.Id,
                    Title = tt.Task.Title,
                    Description = tt.Task.Description
                })
                .ToListAsync();
        }

        public async Task<bool> RemoveTagAsync(Guid taskId, Guid tagId)
        {
            var taskTag = await _context.TaskTags
                .FirstOrDefaultAsync(tt => tt.TaskId == taskId && tt.TagId == tagId);

            if (taskTag == null) return false;

            _context.TaskTags.Remove(taskTag);
            await _context.SaveChangesAsync();
            return true;
        }

    }
}
