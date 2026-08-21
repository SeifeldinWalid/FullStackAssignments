using Microsoft.AspNetCore.Mvc;
using WebApplication1.Model;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{

    [ApiController]
    [Route("/api/task")]
    public class TasksController: ControllerBase
    {

        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }   

        [HttpPost]
        public async Task<IActionResult> CreateTask([FromBody] Tasks task)
        {
            return Created($"api/task/{task.Id}", await _taskService.CreateTask(task));
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetTaskById(int id)
        {
            var data = await _taskService.GetTaskById(id);
            return Ok(new
            {
                Id = data.Id,
                Title = data.Title,
                Description = data.Description,
                UserId = data.UserId,
                UserName = data.User.Name
            });
        }
    }
}
