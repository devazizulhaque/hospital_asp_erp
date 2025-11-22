using Hospital.Application.DTOs;
using Hospital.Application.Services.Contracts;
using Hospital.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;

namespace Hospital.Application.Services.Implementation
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole<long>> _roleManager;

        public AuthService(UserManager<ApplicationUser> userManager,
                           SignInManager<ApplicationUser> signInManager,
                           RoleManager<IdentityRole<long>> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
        }

        // Register and auto-login
        public async Task<AuthResponseDto?> RegisterAsync(RegisterDto dto)
        {
            // Check if user exists
            var existingUser = await _userManager.FindByEmailAsync(dto.Email);
            if (existingUser != null) return null;

            var username = dto.Email.Split('@')[0];
            var user = new ApplicationUser
            {
                UserName = username,
                Email = dto.Email,
                FirstName = dto.FirstName,
                LastName = dto.LastName
            };

            // Create user with hashed password
            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded) return null;

            // ✅ Ensure "User" role exists
            if (!await _roleManager.RoleExistsAsync("User"))
            {
                await _roleManager.CreateAsync(new IdentityRole<long>("User"));
            }

            // Assign the role to the user
            await _userManager.AddToRoleAsync(user, "User");

            // Auto-login
            await _signInManager.SignInAsync(user, isPersistent: true);

            return new AuthResponseDto
            {
                UserId = user.Id.ToString(),
                Email = user.Email,
                FullName = $"{user.FirstName} {user.LastName}"
            };
        }

        // Login
        public async Task<SignInResult> LoginAsync(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null) return SignInResult.Failed;

            return await _signInManager.PasswordSignInAsync(
                user.UserName,
                dto.Password,
                dto.RememberMe,
                lockoutOnFailure: false);
        }

        // Logout
        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }
    }
}
