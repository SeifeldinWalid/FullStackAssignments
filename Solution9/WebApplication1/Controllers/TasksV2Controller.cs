using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Model.DTO;

namespace WebApplication1.Controllers
{
    [ApiController]
    [ApiVersion("2.0")]
    [Route("api/v{version:apiVersion}/tasks")]
    public class TasksV2Controller : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            var tasks = new List<TaskV2Response>
            {
                new TaskV2Response
                {
                    Id = 1,
                    Title = "Learn API Versioning",
                    Status = "completed",
                    DueDate = DateTime.UtcNow.AddDays(7),
                    CreatedAt = DateTime.UtcNow.AddDays(-1)
                }
            };

            return Ok(tasks);
        }
    }
}
