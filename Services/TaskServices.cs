using DotNet_Template_31.Models;
using DotNet_Template_31.Repistories;
using DotNet_Template_31.Repistories.Interfaces;
using DotNet_Template_31.Services.Interfaces;

namespace DotNet_Template_31.Services
{
    public class TaskServices : ITaskServices
    {
        private readonly ITaskRepistory _taskRepistory;

        public TaskServices(ITaskRepistory taskRepistory)
        {
            _taskRepistory = taskRepistory;
        }

        public async Task<TaskItem> CreateTask(TaskItem task)
        {
            return await _taskRepistory.CreateTask(task);
        }

        public async Task<IEnumerable<TaskItem>> GetAll()
        {
            return await _taskRepistory.GetAll();
        }

        public async Task<TaskItem> GetTaskById(int id)
        {
            return await _taskRepistory.GetTaskById(id);
        }
    }
}
