using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using TaskManagementSystem.Models;
using TaskManagementSystem.ViewModels;

namespace TaskManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        public readonly UserManager<ApplicationUser> _userManager;
        public readonly SignInManager<ApplicationUser> _signInManager;

        public HomeController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }
        public IActionResult Index()
        {
            try
            {
                if (User.Identity != null && User.Identity.IsAuthenticated)
                    return RedirectToAction("Index", "Dashboard");

                return RedirectToAction("Login");
            }
            catch
            {
                return RedirectToAction("Error");
            }
        }
        [HttpGet]
        public IActionResult Register()
        {
            try
            {
                return View();
            }
            catch
            {
                return RedirectToAction("Error");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View(model);

                var user = new ApplicationUser
                {
                    FullName = model.FullName,
                    UserName = model.Email,
                    Email = model.Email,
                    EmailConfirmed = true
                };
                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "Member");
                    return RedirectToAction("Index", "Dashboard");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", "Register is failed");
                }
                return View(model);
            }
            catch(Exception e)
            {
                ModelState.AddModelError("", "e.Message");
                return View(model);
            }
            
        }

        [HttpGet]
        public IActionResult Login()
        {
            try
            {
                if (User.Identity != null && User.Identity.IsAuthenticated)
                    return RedirectToAction("Index", "Dashboard");

                return View();
            }
            catch
            {
                return RedirectToAction("Error");
            }
        }

        [HttpPost]

        public async Task<IActionResult> Login(LoginViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View(model);

                var result = await _signInManager.PasswordSignInAsync(
                    model.Email,
                    model.Password,
                    false,
                    false
                    );

                if (result.Succeeded)
                    return RedirectToAction("Index", "Dashboard");

                ModelState.AddModelError("", "Invalid email or password");
                return View(model);
            }
            catch(Exception e)
            {
                ModelState.AddModelError("", e.Message);
                return View(model);
            }
           
        }

        public async Task<IActionResult> Logout()
        {
            try
            {
                await _signInManager.SignOutAsync();
                return RedirectToAction("Login");
            }
            catch (Exception)
            {
                return RedirectToAction("Error");
            }
        }

        public IActionResult AccessDenied()
        {
            try
            {
                return View();
            }
            catch
            {
                return RedirectToAction("Error");
            }
        }
        public IActionResult Privacy()
        {

            try
            {
                return View();
            }
            catch
            {
                return RedirectToAction("Error");
            }
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
