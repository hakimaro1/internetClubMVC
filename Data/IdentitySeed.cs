using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace InternetClub.MVC.Data;

public static class IdentitySeed
{
    public const string StaffRoleName = "Staff";
    public const string DefaultStaffPassword = "Staff!12345";

    public static async Task EnsureStaffUsersAsync(
        IServiceProvider services,
        CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();

        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync(cancellationToken);

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var clubDb = scope.ServiceProvider.GetRequiredService<InternetClubContext>();

        if (!await roleManager.RoleExistsAsync(StaffRoleName))
        {
            var roleResult = await roleManager.CreateAsync(new IdentityRole(StaffRoleName));
            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException("Failed to create Staff role: " +
                                                    string.Join("; ", roleResult.Errors.Select(e => e.Description)));
            }
        }

        var staff = await clubDb.Stuff.AsNoTracking()
            .OrderBy(s => s.Enum)
            .ToListAsync(cancellationToken);

        foreach (var st in staff)
        {
            var userName = $"staff{st.Enum}";

            var user = await userManager.FindByNameAsync(userName);
            if (user is null)
            {
                user = new ApplicationUser
                {
                    UserName = userName,
                    StuffId = st.Id,
                    Email = $"{userName}@local",
                    EmailConfirmed = true,
                };

                var createResult = await userManager.CreateAsync(user, DefaultStaffPassword);
                if (!createResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Failed to create user {userName}: " +
                        string.Join("; ", createResult.Errors.Select(e => e.Description)));
                }
            }

            if (!await userManager.IsInRoleAsync(user, StaffRoleName))
            {
                var addRole = await userManager.AddToRoleAsync(user, StaffRoleName);
                if (!addRole.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Failed to add role {StaffRoleName} to {userName}: " +
                        string.Join("; ", addRole.Errors.Select(e => e.Description)));
                }
            }
        }
    }
}


