using Microsoft.AspNetCore.Identity;

namespace GroceryListOrganizerProject.Models
{
    public class Users : IdentityUser
    {
        public string FullName { get; set; }
        // public string Role{get; set;}
        public bool IsActive{get; set;}
    }
}
