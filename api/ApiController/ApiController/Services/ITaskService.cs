using ApiController.Models;
using ApiController.Models.Dtos;
using Task = ApiController.Models.Task;

namespace ApiController.Services
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskDto>> GetAllAsync();
        Task<TaskDto?> GetByIdAsync(Guid id);
        Task<Task> CreateAsync(Task task);
        Task<bool> UpdateAsync(Guid id, Task task);
        Task<bool> DeleteAsync(Guid id);
        Task<bool> AssociateTagsAsync(Guid taskId, IEnumerable<Guid> tagIds);
    }
}
