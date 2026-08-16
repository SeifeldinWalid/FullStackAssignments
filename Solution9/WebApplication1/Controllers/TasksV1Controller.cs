using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Model.DTO;

namespace WebApplication1.Controllers
{
        [ApiController]
        [ApiVersion("1.0", Deprecated = true)]
        [Route("api/v{version:apiVersion}/tasks")]
        public class TasksV1Controller : ControllerBase
        {
            [HttpGet]
            public IActionResult Get()
            {
                var tasks = new List<TaskV1Response>
            {
                new TaskV1Response { Id = 1, Title = "Learn API Versioning", IsCompleted = true }
            };

                return Ok(tasks);
            } 
        }
}
