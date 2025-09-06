using ApiController.Models;
using ApiController.Services;
using Microsoft.AspNetCore.Mvc;
using ApiController.Models.Dtos;

namespace ApiController.Controllers
{
    [ApiController]
    [Route("api/tasks")]
    public class TasksController : ControllerBase
    {
        private readonly ILogger<TasksController> _logger;
        private readonly ITaskService _taskService;

        public TasksController(ILogger<TasksController> logger, ITaskService taskService)
        {
            _logger = logger;
            _taskService = taskService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            _logger.LogInformation("Retrieving all tasks.");
            var tasks = await _taskService.GetAllAsync();
            return Ok(tasks);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var task = await _taskService.GetByIdAsync(id);
            return task == null ? NotFound() : Ok(task);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTaskDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
                return BadRequest("Title is required.");

            var task = new Models.Task
            {
                Title = dto.Title,
                Description = dto.Description
            };

            var created = await _taskService.CreateAsync(task);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] CreateTaskDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
                return BadRequest("Title is required.");

            var task = new Models.Task
            {
                Id = id,
                Title = dto.Title,
                Description = dto.Description
            };

            var success = await _taskService.UpdateAsync(id, task);
            return success ? NoContent() : NotFound();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var success = await _taskService.DeleteAsync(id);
            return success ? NoContent() : NotFound();
        }

        [HttpPost("{id:guid}/tags")]
        public async Task<IActionResult> AssociateTags(Guid id, [FromBody] IEnumerable<Guid> tagIds)
        {
            var success = await _taskService.AssociateTagsAsync(id, tagIds);
            return success ? NoContent() : NotFound();
        }
    }
}
