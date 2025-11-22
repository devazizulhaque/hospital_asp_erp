using Hospital.WebUI.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hospital.WebUI.Controllers
{
    [Authorize] // Only authenticated users can access
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            // Show the user's username or fallback
            ViewBag.FirstName = User.Identity?.Name ?? "User";
            return View();
        }
    }
}
