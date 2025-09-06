namespace ApiController.Models.Dtos
{
    public class TaskDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public List<TagDto> Tags { get; set; } = new();
    }
}