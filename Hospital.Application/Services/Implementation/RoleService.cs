using Hospital.Application.DTOs;
using Hospital.Application.Services.Contracts;
using Hospital.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Application.Services.Implementation
{
    public class RoleService : IRoleService
    {
        private readonly RoleManager<IdentityRole<long>> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public RoleService(RoleManager<IdentityRole<long>> roleManager,
                           UserManager<ApplicationUser> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }

        public async Task<object> GetRolesAgGridAsync(AgGridRequest request)
        {
            var query = _roleManager.Roles.AsQueryable();

            int totalCount = query.Count();

            // FILTER
            query = query.ApplyAgGridFiltering(request.FilterModel);

            int filteredCount = query.Count();

            // SORT
            query = query.ApplyAgGridSorting(request.SortModel);

            // PAGINATION
            int pageSize = request.EndRow - request.StartRow;
            var data = query.Skip(request.StartRow).Take(pageSize).ToList();

            return new
            {
                rows = data,
                lastRow = filteredCount < request.EndRow ? filteredCount : -1
            };
        }

        public async Task<IdentityRole<long>?> GetRoleByIdAsync(long roleId)
        {
            return await _roleManager.FindByIdAsync(roleId.ToString());
        }

        public async Task<bool> CreateRoleAsync(string roleName)
        {
            if (await _roleManager.RoleExistsAsync(roleName)) return false;

            var result = await _roleManager.CreateAsync(new IdentityRole<long>(roleName));
            return result.Succeeded;
        }

        public async Task<bool> DeleteRoleAsync(long roleId)
        {
            var role = await _roleManager.FindByIdAsync(roleId.ToString());
            if (role == null) return false;

            var result = await _roleManager.DeleteAsync(role);
            return result.Succeeded;
        }

        public async Task<bool> AssignRoleToUserAsync(string userId, string roleName)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return false;

            if (!await _roleManager.RoleExistsAsync(roleName)) return false;

            var result = await _userManager.AddToRoleAsync(user, roleName);
            return result.Succeeded;
        }

        public async Task<List<string>> GetUserRolesAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return new List<string>();

            return (await _userManager.GetRolesAsync(user)).ToList();
        }
    }
}
