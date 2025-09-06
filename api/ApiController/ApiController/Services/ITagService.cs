using ApiController.Models;
using ApiController.Models.Dtos;

namespace ApiController.Services
{
    public interface ITagService
    {
        Task<IEnumerable<TagDto>> GetAllAsync();
        Task<TagDto?> GetByIdAsync(Guid id);
        Task<Tag> CreateAsync(Tag tag);
        Task<bool> UpdateAsync(Guid id, Tag tag);
        Task<bool> DeleteAsync(Guid id);
        Task<IEnumerable<TaskDto>> GetTasksForTagAsync(Guid tagId);
    }
}

