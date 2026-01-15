using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using GroceryListOrganizerProject.Models;
using GroceryListOrganizerProject.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Ensure the connection string is correctly passed here
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<Users, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Seed roles and admin user after application is built
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = services.GetRequiredService<UserManager<Users>>();

    await CreateRoles(roleManager, userManager); // This is now correctly awaited
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

// Seeding roles and creating admin user if necessary
async Task CreateRoles(RoleManager<IdentityRole> roleManager, UserManager<Users> userManager)
{
    string[] roleNames = { "Admin", "User" };

    foreach (var roleName in roleNames)
    {
        var roleExist = await roleManager.RoleExistsAsync(roleName);
        if (!roleExist)
        {
            var role = new IdentityRole(roleName);
            await roleManager.CreateAsync(role);
        }
    }

    // Optionally, create an Admin user if you want to automatically create one
    var adminUser = await userManager.FindByEmailAsync("admin@example.com");
    if (adminUser == null)
    {
        var admin = new Users
        {
            UserName = "admin@example.com",
            Email = "admin@example.com",
            FullName = "Admin User",
            IsActive = true
        };
        var result = await userManager.CreateAsync(admin, "Admin@1234");
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(admin, "Admin");
        }
    }
}

