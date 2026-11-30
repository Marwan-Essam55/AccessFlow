using Microsoft.AspNetCore.Identity;
using System.Data;
using AccessFlow;
using Microsoft.EntityFrameworkCore;

namespace AccessFlowAPI.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            // Create a temporary scope to resolve scoped services like AppDbcontext and Identity managers
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbcontext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<Role>>();

            // 1. Seed Core System Roles
            var roles = new List<Role>
            {
                new Role { Name = "Employee", Code = "EMP" },
                new Role { Name = "Manager", Code = "MGR" },
                new Role { Name = "IT", Code = "IT" }
            };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role.Name!))
                {
                    await roleManager.CreateAsync(role);
                }
            }

            // 2. Seed Initial Users (Seed Manager first to link ManagerId to the Employee)
            var managerEmail = "sara.manager@accessflow.com";
            var manager = await userManager.FindByEmailAsync(managerEmail);
            if (manager == null)
            {
                manager = new User
                {
                    UserName = managerEmail,
                    Email = managerEmail,
                    DisplayName = "Sara Mahmoud",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(manager, "Pass@1234");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(manager, "Manager");
                }
            }

            var empEmail = "ahmed.emp@accessflow.com";
            if (await userManager.FindByEmailAsync(empEmail) == null)
            {
                var employee = new User
                {
                    UserName = empEmail,
                    Email = empEmail,
                    DisplayName = "Ahmed Hassan",
                    ManagerId = manager.Id, // Assign Sara as Ahmed's direct manager
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(employee, "Pass@1234");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(employee, "Employee");
                }
            }

            var itEmail = "omar.it@accessflow.com";
            if (await userManager.FindByEmailAsync(itEmail) == null)
            {
                var itUser = new User
                {
                    UserName = itEmail,
                    Email = itEmail,
                    DisplayName = "Omar Khaled",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(itUser, "Pass@1234");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(itUser, "IT");
                }
            }

            if (!await context.ResourceCategories.AnyAsync())
            {
                var category = new ResourceCategory
                {
                    Name = "Administrative Reports"
                };
                context.ResourceCategories.Add(category);
                await context.SaveChangesAsync();

                var complaintsResource = new Resource
                {
                    CategoryId = category.CategoryId,
                    Code = "complaints-report",
                    Name = "Customer Complaints Report"
                };

                var auditResource = new Resource
                {
                    CategoryId = category.CategoryId,
                    Code = "finance-audit-logs",
                    Name = "Financial Audit Logs"
                };

                context.Resources.AddRange(complaintsResource, auditResource);
                await context.SaveChangesAsync();

                var permissions = new List<Permission>
                {
                    new Permission { ResourceId = complaintsResource.ResourceId, Operation = "Read" },
                    new Permission { ResourceId = complaintsResource.ResourceId, Operation = "Export" },
                    new Permission { ResourceId = auditResource.ResourceId, Operation = "Read" }
                };
                context.Permissions.AddRange(permissions);
                await context.SaveChangesAsync();
            }
        }
    }
}
