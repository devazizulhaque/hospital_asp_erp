using Hospital.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Hospital.WebUI.Controllers
{
    public class UserController(ILogger<UserController> logger, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole<long>> roleManager) : Controller
    {
        private readonly ILogger<UserController> _logger = logger;
        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly RoleManager<IdentityRole<long>> _roleManager = roleManager;

        public IActionResult Index()
        {
            return View(_userManager.Users.ToList());
        }

        public IActionResult Roles()
        {
            var roles = _roleManager.Roles.ToList();
            return View(roles);
        }


    }
}
