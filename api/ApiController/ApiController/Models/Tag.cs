using System.ComponentModel.DataAnnotations;

namespace ApiController.Models
{
    public class Tag
    {
        [Key]
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<TaskTag> TaskTags { get; set; } = new List<TaskTag>();
    }
}
