using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Data;
using TaskManagementSystem.IServices;
using TaskManagementSystem.Models;
using TaskManagementSystem.ViewModels;

namespace TaskManagementSystem.Services
{
    public class TaskService : ITaskService
    {
        private readonly ApplicationDbContext _context;
        public TaskService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProjectTask>> GetAllTasksAsync()
        {
            return await _context.ProjectTasks
                .Include(x => x.Project)
                .Include(x => x.AssignedToUser)
                .ToListAsync();
        }
        public async Task<List<ProjectTask>> GetTasksByProjectIdAsync(int projectId)
        {
            return await _context.ProjectTasks
                .Include(x => x.Project)
                .Include(x => x.AssignedToUser)
                .Where(x => x.ProjectId == projectId)
                .ToListAsync();
        }

        public async Task<List<ProjectTask>> GetTasksForMemberAsync(string userId)
        {
            return await _context.ProjectTasks
                    .Include(x => x.Project)
                    .Include(x => x.AssignedToUser)
                    .Where(x => x.AssignedToUserId == userId)
                    .ToListAsync();
        }

        public async Task<ProjectTask> GetTaskByIdAsync(int id)
        {
            return await _context.ProjectTasks
                    .Include(x => x.Project)
                    .Include(x => x.AssignedToUser)
                    .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task CreateTaskAsync(TaskCreateViewModel model)
        {
            var task = new ProjectTask
            {
                Title = model.Title,
                Description = model.Description,
                ProjectId = model.ProjectId,
                AssignedToUserId = model.AssignedToUserId,
                Status = model.Status
            };
            _context.ProjectTasks.Add(task);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateTaskAsync(TaskCreateViewModel model)
        {
            var task = await _context.ProjectTasks.FindAsync(model.Id);

            if (task == null)
                return;

            task.Title = model.Title;
            task.Description = model.Description;
            task.ProjectId = model.ProjectId;
            task.AssignedToUserId = model.AssignedToUserId;
            task.Status = model.Status;

            await _context.SaveChangesAsync();
        }

        public async Task UpdateTaskStatusAsync(int taskId, TaskProgressStatus status, string userId)
        {
            var task = await _context.ProjectTasks.FirstOrDefaultAsync(x => x.Id == taskId && x.AssignedToUserId == userId);

            if (task == null)
                return;

            task.Status = status;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteTaskAsync(int id)
        {
            var task = await _context.ProjectTasks.FindAsync(id);

            if (task == null)
                return;

            _context.ProjectTasks.Remove(task);
            await _context.SaveChangesAsync();
        }
    }
}
