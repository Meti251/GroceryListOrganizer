// Models/GroceryItem.cs
using GroceryListOrganizerProject.Models;

// Models/GroceryItem.cs
namespace GroceryListOrganizerProject.Models
{
    public class GroceryItem
    {
        public int Id { get; set; }  // Primary key
        public string Name { get; set; }
        public bool IsPurchased { get; set; } 
        public string? Category { get; set; } 
        // Add a foreign key to the User
        public string UserId { get; set; }
        
    }
}
