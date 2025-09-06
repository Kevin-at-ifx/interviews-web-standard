using System.ComponentModel.DataAnnotations;

namespace ApiController.Models
{
    public class Task
    {
        [Key]
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public ICollection<TaskTag> TaskTags { get; set; } = new List<TaskTag>();
    }
}
