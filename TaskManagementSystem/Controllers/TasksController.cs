using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TaskManagementSystem.IServices;
using TaskManagementSystem.Models;
using TaskManagementSystem.ViewModels;

namespace TaskManagementSystem.Controllers
{
    [Authorize]
    public class TasksController : Controller
    {
        private readonly ITaskService _taskService;
        private readonly IProjectService _projectService;
        private readonly UserManager<ApplicationUser> _userManager;

        public TasksController(ITaskService taskService, IProjectService projectService, UserManager<ApplicationUser> userManager)
        {
            _taskService = taskService;
            _projectService = projectService;
            _userManager = userManager;
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            try
            {
                var tasks = await _taskService.GetAllTasksAsync();
                return View(tasks);
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");
            }
        }

        [Authorize(Roles = "Member")]
        public async Task<IActionResult> MyTasks()
        {
            try
            {
                var userId = _userManager.GetUserId(User);
                var tasks = await _taskService.GetTasksForMemberAsync(userId);
                return View(tasks);
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            try
            {
                var model = await LoadTaskDropdowns(new TaskCreateViewModel());
                return View(model);
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(TaskCreateViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    model = await LoadTaskDropdowns(model);
                    return View(model);
                }

                await _taskService.CreateTaskAsync(model);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);

                model = await LoadTaskDropdowns(model);

                return View(model);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]

        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var task = await _taskService.GetTaskByIdAsync(id);

                if (task == null)
                    return NotFound();

                var model = new TaskCreateViewModel
                {
                    Id = task.Id,
                    Title = task.Title,
                    Description = task.Description,
                    ProjectId = task.ProjectId,
                    AssignedToUserId = task.AssignedToUserId,
                    Status = task.Status
                };

                model = await LoadTaskDropdowns(model);
                return View(model);
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]

        public async Task<IActionResult> Edit(TaskCreateViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    model = await LoadTaskDropdowns(model);
                    return View(model);
                }

                await _taskService.UpdateTaskAsync(model);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);

                model = await LoadTaskDropdowns(model);

                return View(model);
            }
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _taskService.DeleteTaskAsync(id);
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");
            }
        }

        [Authorize(Roles ="Member")]
        [HttpPost]
        public async Task<IActionResult> UpdateStatus(TaskStatusUpdateViewModel model)
        {
            try
            {
                var userId = _userManager.GetUserId(User);

                await _taskService.UpdateTaskStatusAsync(
                    model.TaskId,
                    model.Status,
                    userId
                    );

                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                return RedirectToAction("Error", "Home");
            }
        }

        private async Task<TaskCreateViewModel> LoadTaskDropdowns(TaskCreateViewModel model)
        {
            try
            {
                var projects = await _projectService.GetAllProjectsAsync();
                var members = await _userManager.GetUsersInRoleAsync("Member");

                model.Projects = projects.Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                }).ToList();

                model.Members = members.Select(x => new SelectListItem
                {
                    Text = x.FullName + " - " + x.Email,
                    Value = x.Id
                }).ToList();

                return model;
            }
            catch
            {
                return model;
            }
        }
    }
}
