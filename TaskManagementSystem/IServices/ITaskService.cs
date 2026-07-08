using TaskManagementSystem.Models;
using TaskManagementSystem.ViewModels;

namespace TaskManagementSystem.IServices
{
    public interface ITaskService
    {
        Task<List<ProjectTask>> GetAllTasksAsync();
        Task<List<ProjectTask>> GetTasksByProjectIdAsync(int projectId);
        Task<List<ProjectTask>> GetTasksForMemberAsync(string userId);
        Task<ProjectTask> GetTaskByIdAsync(int id);
        Task CreateTaskAsync(TaskCreateViewModel model);
        Task UpdateTaskAsync(TaskCreateViewModel model);
        Task UpdateTaskStatusAsync(int taskId, TaskProgressStatus status, string userId);
        Task DeleteTaskAsync(int id);
    }
}
