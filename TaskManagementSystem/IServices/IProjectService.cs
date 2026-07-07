using TaskManagementSystem.Models;
using TaskManagementSystem.ViewModels;

namespace TaskManagementSystem.IServices
{
    public interface IProjectService
    {
        Task<List<Project>> GetAllProjectsAsync();
        Task<Project> GetProjectByIdAsync(int id);
        Task CreateProjectAsync(ProjectViewModel model, string userId);

        Task UpdateProjectAsync(ProjectViewModel model);
        Task DeleteProjectAsync(int id);
    }
}
