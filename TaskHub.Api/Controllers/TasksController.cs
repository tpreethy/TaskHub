
using Microsoft.AspNetCore.Mvc;
using TaskHub.Application.DTOs.Tasks;
using TaskHub.Application.Services;

namespace TaskHub.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly TasksService _tasksService;
        public TasksController(TasksService tasksService) { 
            _tasksService = tasksService;
        }

        [HttpGet]       
        public async Task<IActionResult> Get(CancellationToken ct)
        {
            Guid userId = Guid.Parse("11111111-1111-1111-1111-111111111111");
            var tasks= await _tasksService.GetTasksAsync(userId, ct);
            return Ok(tasks);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTaskRequest request,CancellationToken ct)
        {
            Guid userId = Guid.Parse("11111111-1111-1111-1111-111111111111");
            var result = await _tasksService.CreateTaskAsync(userId, request.Title, ct);
            return Ok(result);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id,CancellationToken ct)
        {
            Guid userId = Guid.Parse("11111111-1111-1111-1111-111111111111");
            var result = await _tasksService.DeleteTaskAsync(userId, id, ct);
            return Ok(result);
        }
    }
}
