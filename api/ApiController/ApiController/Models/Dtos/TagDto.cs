namespace ApiController.Models.Dtos
{
    public class TagDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class SimpleTaskDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
    }
}
