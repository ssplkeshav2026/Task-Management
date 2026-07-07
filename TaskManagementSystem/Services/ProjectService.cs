using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Data;
using TaskManagementSystem.IServices;
using TaskManagementSystem.Models;
using TaskManagementSystem.ViewModels;

namespace TaskManagementSystem.Services
{
    public class ProjectService:IProjectService
    {
        private readonly ApplicationDbContext _context;

        public ProjectService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Project>> GetAllProjectsAsync()
        {
            return await _context.Projects
                .Include(x=>x.CreatedByUser)
                .ToListAsync();
        }

        public async Task<Project> GetProjectByIdAsync(int id)
        {
            return await _context.Projects
                .Include(x => x.Tasks)
                .ThenInclude(x => x.AssignedToUser)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task CreateProjectAsync(ProjectViewModel model,string UserId)
        {
            var project = new Project
            {
                Name = model.Name,
                Description = model.Description,
                CreatedByUserId = UserId
            };

            _context.Projects.Add(project);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateProjectAsync(ProjectViewModel model)
        {
            var project = await _context.Projects.FindAsync(model.Id);

            if (project == null)
                return;

                project.Name= model.Name;
            project.Description= model.Description;

            await _context.SaveChangesAsync();
        }
         
        public async Task DeleteProjectAsync(int id)
        {
           var project = await _context.Projects.FindAsync(id);

            if (project == null)
                return;
                   
            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();
        }
    }
}
