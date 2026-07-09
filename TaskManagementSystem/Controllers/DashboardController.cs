using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagementSystem.IServices;

namespace TaskManagementSystem.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IUserService _userService;
        public DashboardController(IUserService userService)
        {
            _userService = userService;
        }
        public IActionResult Index()
        {
            try
            {
                if (User.IsInRole("Admin"))
                {
                    return RedirectToAction("Index", "Projects");

                }

                return RedirectToAction("MyTasks", "Tasks");
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");
            }
        }

        [Authorize(Roles ="Admin")]
        public async Task<IActionResult> Members()
        {
            try
            {
                var members = await _userService.GetAllMemberAsync();
                return View(members);
            }
            catch
            {
                return RedirectToAction("Error", "Home");
            }
        }

    }
}
