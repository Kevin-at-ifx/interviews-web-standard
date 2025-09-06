using ApiController.Models;
using ApiController.Services;
using ApiController.Models.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace ApiController.Controllers
{
    [ApiController]
    [Route("api/tags")]
    public class TagsController : ControllerBase
    {
        private readonly ITagService _tagService;
        public TagsController(ITagService tagService) => _tagService = tagService;

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _tagService.GetAllAsync());

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var tag = await _tagService.GetByIdAsync(id);
            return tag == null ? NotFound() : Ok(tag);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTagDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest("Name is required.");

            var tag = new Tag { Name = dto.Name };
            var created = await _tagService.CreateAsync(tag);

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] CreateTagDto dto)
        {
            var tag = new Tag { Id = id, Name = dto.Name };
            var success = await _tagService.UpdateAsync(id, tag);
            return success ? NoContent() : NotFound();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var success = await _tagService.DeleteAsync(id);
            return success ? NoContent() : NotFound();
        }

        [HttpGet("{id:guid}/tasks")]
        public async Task<IActionResult> GetTasksForTag(Guid id)
        {
            var tasks = await _tagService.GetTasksForTagAsync(id);
            return Ok(tasks);
        }
    }
}
