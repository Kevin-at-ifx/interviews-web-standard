using System.ComponentModel.DataAnnotations;

namespace ApiController.Models
{
    public class TaskTag
    {
        [Key]
        public Guid TaskId { get; set; }
        public Task Task { get; set; }
        public Guid TagId { get; set; }
        public Tag Tag { get; set; }
    }
}
