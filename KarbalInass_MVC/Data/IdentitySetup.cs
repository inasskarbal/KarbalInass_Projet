namespace KarbalInass_MVC.Data;

public static class IdentitySetup
{
    public static async Task Initialize(IServiceProvider services, IConfiguration config)
    {
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var name in new[] { "User", "Admin" })
            if (!await roles.RoleExistsAsync(name))
                Check(await roles.CreateAsync(new IdentityRole(name)));

        var email = config["Admin:Email"];
        var password = config["Admin:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password)) return;
        var users = services.GetRequiredService<UserManager<ApplicationUser>>();
        // Ne jamais promouvoir un compte préexistant.
        if (await users.FindByEmailAsync(email) != null) return;
        var admin = new ApplicationUser
        {
            Email = email, UserName = email, FirstName = "Admin", LastName = "OUTSIDE"
        };
        var db = services.GetRequiredService<ApplicationDbContext>();
        await using var transaction = await db.Database.BeginTransactionAsync();
        Check(await users.CreateAsync(admin, password));
        Check(await users.AddToRolesAsync(admin, new[] { "User", "Admin" }));
        await transaction.CommitAsync();
    }

    private static void Check(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Code)));
    }
}
