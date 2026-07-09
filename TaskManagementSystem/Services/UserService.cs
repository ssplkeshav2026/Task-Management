using Microsoft.AspNetCore.Identity;
using TaskManagementSystem.IServices;
using TaskManagementSystem.Models;

namespace TaskManagementSystem.Services
{
    public class UserService:IUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        public UserService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<List<ApplicationUser>> GetAllMemberAsync()
        {
           var members= await _userManager.GetUsersInRoleAsync("Member");
            return members.ToList();
        }
    }
}
