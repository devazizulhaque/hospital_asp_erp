using Hospital.Application.DTOs;
using Hospital.Application.Services.Contracts;
using Hospital.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Application.Services.Implementation
{
    public class AccountService(UserManager<ApplicationUser> userManager,
                          SignInManager<ApplicationUser> signInManager,
                          RoleManager<IdentityRole<long>> roleManager) : IAccountService
    {
        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly SignInManager<ApplicationUser> _signInManager = signInManager;
        private readonly RoleManager<IdentityRole<long>> _roleManager = roleManager;

        public async Task<IdentityResult> RegisterAsync(UserDto dto)
        {
            var user = new ApplicationUser
            {
                UserName = dto.Email,
                Email = dto.Email,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                City = dto.City ?? string.Empty,
                Designation = dto.Designation ?? string.Empty,
                RegionCode = dto.RegionCode ?? string.Empty,
                IsSuperAdminDefault = dto.IsSuperAdminDefault,
                IsAdminDefault = dto.IsAdminDefault,
                Qualification = dto.Qualification ?? string.Empty,
                BloodGroup = dto.BloodGroup ?? string.Empty,
                Dob = dto.Dob,
                HospitalName = dto.HospitalName,
                TenantId = dto.TenantId ?? string.Empty,
                FacebookUrl = dto.FacebookUrl ?? string.Empty,
                TwitterUrl = dto.TwitterUrl ?? string.Empty,
                InstagramUrl = dto.InstagramUrl ?? string.Empty,
                LinkedInUrl = dto.LinkedInUrl ?? string.Empty,
                Language = dto.Language,
                ThemeMode = dto.ThemeMode,
                Status = dto.Status,
                HospitalTypeId = dto.HospitalTypeId
            };

            var result = await _userManager.CreateAsync(user, dto.Password);

            if (result.Succeeded && !string.IsNullOrEmpty(dto.Role))
            {
                if (!await _roleManager.RoleExistsAsync(dto.Role))
                    await _roleManager.CreateAsync(new IdentityRole<long>(dto.Role));

                await _userManager.AddToRoleAsync(user, dto.Role);
            }

            if (result.Succeeded)
                await _signInManager.SignInAsync(user, false);

            return result;
        }

        public async Task<SignInResult> LoginAsync(string email, string password, bool rememberMe)
        {
            return await _signInManager.PasswordSignInAsync(email, password, rememberMe, false);
        }

        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }

        Task<IdentityResult> IAccountService.RegisterAsync(RegisterDto dto)
        {
            throw new NotImplementedException();
        }

        Task<SignInResult> IAccountService.LoginAsync(string email, string password, bool rememberMe)
        {
            throw new NotImplementedException();
        }

        Task IAccountService.LogoutAsync()
        {
            throw new NotImplementedException();
        }
    }
}
