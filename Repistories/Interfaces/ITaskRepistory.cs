using DotNet_Template_31.Models;

namespace DotNet_Template_31.Repistories.Interfaces
{
    public interface ITaskRepistory
    {
        public Task<TaskItem?> GetTaskById(int id);
        public Task UpdateTask(TaskItem task);
        public Task DeleteTask(TaskItem task);
        Task<TaskItem> CreateTask(TaskItem task);
        Task<List<TaskItem>> GetAll();

    }
}
