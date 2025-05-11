using DataAccessLayer.Interfaces;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Services
{
    public class RoleViewService
    {
        private readonly IRoleRepository _roleRepo;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public RoleViewService(IRoleRepository roleRepo, IHttpContextAccessor httpContextAccessor)
        {
            _roleRepo = roleRepo;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<bool> IsUserInRole(string roleName)
        {
            var username = _httpContextAccessor.HttpContext?.User?.Identity?.Name;
            if (string.IsNullOrEmpty(username))
                return false;

            return await _roleRepo.IsUserInRoleAsync(username, roleName);
        }

        public async Task<List<string>> GetUserRoles()
        {
            var username = _httpContextAccessor.HttpContext?.User?.Identity?.Name;
            if (string.IsNullOrEmpty(username))
                return new List<string>();

            // You'll need to implement this method in your RoleRepository
            return await _roleRepo.GetUserRolesAsync(username);
        }
    }
}
