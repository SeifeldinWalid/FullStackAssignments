using DotNet_Template_31.DTOs;
using DotNet_Template_31.Models;

namespace DotNet_Template_31.Services.Interfaces
{
    public interface ITaskServices
    {
        public Task<TaskItem> GetTaskById(int id);
        Task UpdateTask(TaskItem task, UpdateTaskDto dto);
        Task DeleteTask(TaskItem task);
    }
}
