using Hospital.Application.DTOs;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Application.Services.Contracts
{
    public interface IRoleService
    {
        Task<object> GetRolesAgGridAsync(AgGridRequest request);
        Task<IdentityRole<long>?> GetRoleByIdAsync(long roleId);
        Task<bool> CreateRoleAsync(string roleName);
        Task<bool> DeleteRoleAsync(long roleId);
        Task<bool> AssignRoleToUserAsync(string userId, string roleName);
        Task<List<string>> GetUserRolesAsync(string userId);
    }
}
