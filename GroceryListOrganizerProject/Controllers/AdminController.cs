using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GroceryListOrganizerProject.Data;
using GroceryListOrganizerProject.Models;
using GroceryListOrganizerProject.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace GroceryListOrganizerProject.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<Users> _userManager; // Inject UserManager
        private readonly RoleManager<IdentityRole> _roleManager;

        // Constructor injection
        public AdminController(AppDbContext context, UserManager<Users> userManager, RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // Admin Dashboard to view all users
        public async Task<IActionResult> AdminDashboard(string search)
        {
            var users = string.IsNullOrEmpty(search)
                ? await _context.Users.ToListAsync()
                : await _context.Users
                    .Where(u => u.FullName.Contains(search) || u.Email.Contains(search))
                    .ToListAsync();

            // Get roles for each user
            var userRoles = new List<(Users user, List<string> roles)>();
            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user); // Get roles asynchronously
                userRoles.Add((user, roles.ToList()));
            }

            ViewBag.SearchTerm = search;
            return View(userRoles); // Pass both users and their roles
        }

        // Edit User details
        public async Task<IActionResult> EditUser(string id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            // Map user to ViewModel
            var viewModel = new EditUserViewModel
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                IsActive = user.IsActive
            };

            return View(viewModel);
        }

        // Handle Post request to update user details
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(EditUserViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _context.Users.FindAsync(model.Id);
                if (user == null) return NotFound();

                // Update only the relevant fields
                user.FullName = model.FullName;
                user.Email = model.Email;
                user.IsActive = model.IsActive;

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(AdminDashboard));
            }
            return View(model);
        }

        // Toggle user account status (active/inactive)
        public async Task<IActionResult> ToggleStatus(string id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            user.IsActive = !user.IsActive;
            _context.Update(user);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(AdminDashboard));
        }

        // Delete user
        public async Task<IActionResult> DeleteUser(string id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(AdminDashboard));
        }

        // Get action to show the Create User form
        public IActionResult CreateUser()
        {
            var model = new CreateUserViewModel(); // Initialize the model
            return View(model); // Pass the model to the view
        }

        // Create new user
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateUser(CreateUserViewModel model)
        {
            if (ModelState.IsValid)
            {
                var newUser = new Users
                {
                    FullName = model.FullName,
                    Email = model.Email,
                    UserName = model.Email, // Use email as the username
                    IsActive = model.IsActive
                };

                var result = await _userManager.CreateAsync(newUser, model.Password);

                if (result.Succeeded)
                {
                    // Assign role to the user
                    if (!string.IsNullOrEmpty(model.Role))
                    {
                        if (!await _roleManager.RoleExistsAsync(model.Role))
                        {
                            await _roleManager.CreateAsync(new IdentityRole(model.Role));
                        }

                        var addRoleResult = await _userManager.AddToRoleAsync(newUser, model.Role);
                        if (!addRoleResult.Succeeded)
                        {
                            foreach (var error in addRoleResult.Errors)
                            {
                                ModelState.AddModelError(string.Empty, error.Description);
                            }
                            return View(model);
                        }
                    }

                    return RedirectToAction("AdminDashboard");
                }

                // Add errors to ModelState if user creation fails
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            return View(model);
        }
    }
}
