using TaskManagementSystem.Models;

namespace TaskManagementSystem.IServices
{
    public interface IUserService
    {
        Task<List<ApplicationUser>> GetAllMemberAsync();
    }
}
