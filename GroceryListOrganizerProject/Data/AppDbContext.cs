using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using GroceryListOrganizerProject.Models;

namespace GroceryListOrganizerProject.Data
{
    public class AppDbContext : IdentityDbContext<Users>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
            {

            }
public DbSet<GroceryItem> GroceryItems { get; set; }
    }
}
