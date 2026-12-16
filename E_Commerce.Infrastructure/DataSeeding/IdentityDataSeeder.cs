using E_Commerce.Domain.Contract;
using E_Commerce.Infrastructure.Identity.Data;
using E_Commerce.Infrastructure.Identity.Entites;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructure.DataSeeding
{
    public class IdentityDataSeeder : IDataSeeder
    {
        private readonly StoreIdentityDbContext dbContext;
        private readonly UserManager<ApplicationUser> userManage;
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly ILogger<IdentityDataSeeder> logger;

        public IdentityDataSeeder(StoreIdentityDbContext dbContext, 
            UserManager<ApplicationUser> userManage,
            RoleManager<IdentityRole> roleManager,
            ILogger<IdentityDataSeeder> logger)
        {
            this.dbContext = dbContext;
            this.userManage = userManage;
            this.roleManager = roleManager;
            this.logger = logger;
        }
        public async Task SeedDataAsync(CancellationToken ct = default)
        {
            try
            {
                var pendingMigrations = await dbContext.Database.GetPendingMigrationsAsync();
                if (pendingMigrations.Any())
                {
                    await dbContext.Database.MigrateAsync();
                }
                if (!await roleManager.Roles.AnyAsync())
                {
                    await roleManager.CreateAsync(new IdentityRole("Admin"));
                    await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                }
                if (!await userManage.Users.AnyAsync())
                {
                    var admin = new ApplicationUser()
                    {
                        UserName = "BelalAmr",
                        PhoneNumber = "01000000000",
                        Email = "belalageez@gmail.com",
                        FirstName = "Belal",
                        LastName = "Amr"
                    };
                    var createRes = await userManage.CreateAsync(admin, "P@ssw0rd");
                    if (createRes.Succeeded)
                    {
                        await userManage.AddToRoleAsync(admin, "SuperAdmin");
                    }
                    else
                    {
                        var errors = string.Join(';', createRes.Errors.Select(e => e.Description));
                        logger.LogWarning($"Cannot Seed Default Admin :: {errors}");
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError($"Identity Data Seeding Faile ::{ex.Message}");
                return;
            }
        }
    }
}
