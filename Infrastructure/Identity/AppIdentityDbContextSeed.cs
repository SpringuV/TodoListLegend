using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Core.Constants;
using Infrastructure.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Identity
{
    public class AppIdentityDbContextSeed
    {
        public static async Task SeedAsync(AppIdentityDbContext identityDbContext,
            UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            if (identityDbContext.Database.IsNpgsql())
            {
                await identityDbContext.Database.MigrateAsync();
            }

            if (!await roleManager.RoleExistsAsync(Constants.ADMINISTRATORS))
            {
                // create role "admin" if it doesn't exist
                await roleManager.CreateAsync(new IdentityRole(Constants.ADMINISTRATORS));
            }

            if (!await roleManager.RoleExistsAsync(Constants.USERS))
            {
                await roleManager.CreateAsync(new IdentityRole(Constants.USERS));
            }
            

            // create default admin if it doesn't exist
            const string adminUserName = "spring-admin@anhvu.com";
            if (await userManager.FindByNameAsync(adminUserName) == null)
            {
                var defaultAdmin = new ApplicationUser
                {
                    UserName = adminUserName,
                    Email = "xuanvuaudi2002@gmail.com"
                };
                var adminResult = await userManager.CreateAsync(defaultAdmin, AuthorizationConstants.DEFAULT_PASSWORD);
                if (!adminResult.Succeeded) throw new Exception(string.Join(", ", adminResult.Errors.Select(e => e.Description)));
                await userManager.AddToRoleAsync(defaultAdmin, Constants.ADMINISTRATORS);
            }

            // create default user if it doesn't exist
            const string defaultUserUserName = "spring-user@anhvu.com";
            if (await userManager.FindByNameAsync(defaultUserUserName) == null)
            {
                var defaultUser = new ApplicationUser
                {
                    UserName = defaultUserUserName,
                    Email = "tranxuanvu0210@gmail.com"
                };
                var userResult = await userManager.CreateAsync(defaultUser, AuthorizationConstants.DEFAULT_PASSWORD);
                if (!userResult.Succeeded) throw new Exception(string.Join(", ", userResult.Errors.Select(e => e.Description)));
                await userManager.AddToRoleAsync(defaultUser, Constants.USERS);
            }
            
        }
    }
}
