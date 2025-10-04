using Hospital.Application.DTOs;
using Hospital.Application.Services.Contracts;
using Hospital.Application.Services.Implementation;
using Hospital.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Hospital.WebUI.Controllers
{
    public class AccountController(ILogger<AccountController> logger, IAuthService authService) : Controller
    {
        private readonly ILogger<AccountController> _logger = logger;
        private readonly IAuthService _authService = authService;

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register() => View();

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            var result = await _authService.RegisterAsync(dto);

            // Fix CS1579: Cast result.Errors to IEnumerable if possible
            if (result != null && result.Succeeded == "true")
                return RedirectToAction("Index", "Home");

            if (result?.Errors is IEnumerable<object> errors)
            {
                foreach (var errorObj in errors)
                {
                    var error = errorObj as dynamic;
                    string message = error?.Description
                                     ?? errorObj?.ToString()
                                     ?? "Unknown error occurred";
                    ModelState.AddModelError(string.Empty, message);
                }
            }

            return View(dto);
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login() => View();

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var result = await _authService.LoginAsync(dto);

            if (result != null && result.Succeeded == "true")
                return RedirectToAction("Index", "Home");

            ModelState.AddModelError("", "Invalid login attempt");
            return View();
        }
    }
}
