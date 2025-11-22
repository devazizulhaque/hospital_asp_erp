using Hospital.Application.DTOs;
using Hospital.Application.Services.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hospital.WebUI.Controllers
{
    //[Authorize(Roles = "Admin,Super Admin")]
    [Authorize]
    public class RoleController : Controller
    {
        private readonly IRoleService _roleService;

        public RoleController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        // Return roles in JSON (for DataTable, ag-Grid, etc.)
        [HttpPost]
        public async Task<IActionResult> GetRoles([FromBody] AgGridRequest request)
        {
            var result = await _roleService.GetRolesAgGridAsync(request);
            return Ok(result);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string roleName)
        {
            if (string.IsNullOrEmpty(roleName))
            {
                ModelState.AddModelError("", "Role name is required.");
                return View();
            }

            var success = await _roleService.CreateRoleAsync(roleName);
            if (!success)
            {
                ModelState.AddModelError("", "Role already exists.");
                return View();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(long roleId)
        {
            await _roleService.DeleteRoleAsync(roleId);
            return RedirectToAction(nameof(Index));
        }
    }
}
