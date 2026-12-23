using Microsoft.AspNetCore.Identity;
using WebApplication1.Models.Identity;

namespace WebApplication1.Services
{
    /// <summary>
    /// Seeds the required application roles into the database.
    /// </summary>
    public class RoleSeeder
    {
        private readonly RoleManager<ApplicationRole> _roleManager;

        private static readonly string[] RequiredRoles =
        {
            "Admin",
            "Accounts",
            "Technical",
            "RetailEmployee",
            "Customer"
        };

        public RoleSeeder(RoleManager<ApplicationRole> roleManager)
        {
            _roleManager = roleManager;
        }

        public async Task SeedRolesAsync()
        {
            foreach (var roleName in RequiredRoles)
            {
                if (!await _roleManager.RoleExistsAsync(roleName))
                {
                    var role = new ApplicationRole
                    {
                        Name = roleName,
                    };

                    var result = await _roleManager.CreateAsync(role);
                    if (!result.Succeeded)
                    {
                        throw new InvalidOperationException(
                            $"Failed to create role '{roleName}': {string.Join("; ", result.Errors.Select(e => e.Description))}");
                    }
                }
            }
        }

        
    }
}
