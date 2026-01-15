using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GroceryListOrganizerProject.Data;
using GroceryListOrganizerProject.Models;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace GroceryListOrganizerProject.Controllers
{
    [Authorize]
    public class GroceryController : Controller
    {
        private readonly UserManager<Users> _userManager;
        private readonly AppDbContext _context;

        public GroceryController(UserManager<Users> userManager, AppDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        // GET: Grocery/List
      public async Task<IActionResult> List(string category)
{
    var user = await _userManager.GetUserAsync(User);
    var query = _context.GroceryItems.AsQueryable();

    if (!string.IsNullOrEmpty(category))
    {
        if (Enum.TryParse<GroceryCategory>(category, out var selectedCategory))
        {
            // Filter items by category
            query = query.Where(i => i.Category == selectedCategory.ToString());
        }
    }

    var items = query.Where(i => i.UserId == user.Id).ToList();

    // Populate categories for the dropdown
    ViewBag.Categories = Enum.GetValues(typeof(GroceryCategory))
        .Cast<GroceryCategory>()
        .Select(c => new SelectListItem
        {
            Value = c.ToString(),
            Text = c.ToString()
        })
        .ToList();

    ViewBag.SelectedCategory = category;
    return View(items);
}

        // GET: Grocery/Create
public IActionResult Create()
{
    // Populate categories for the dropdown
    ViewBag.Categories = Enum.GetValues(typeof(GroceryCategory))
        .Cast<GroceryCategory>()
        .Select(c => new SelectListItem
        {
            Value = c.ToString(),
            Text = c.ToString()
        })
        .ToList();

    return View();
}

// POST: Grocery/Create
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(GroceryItem groceryItem)
{
    if (ModelState.IsValid)
    {
        var user = await _userManager.GetUserAsync(User);
        groceryItem.UserId = user.Id;

        _context.Add(groceryItem);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(List));
    }

    // Re-populate categories if model validation fails
    ViewBag.Categories = Enum.GetValues(typeof(GroceryCategory))
        .Cast<GroceryCategory>()
        .Select(c => new SelectListItem
        {
            Value = c.ToString(),
            Text = c.ToString()
        })
        .ToList();

    return View(groceryItem);
}

        
        // GET: Grocery/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var groceryItem = await _context.GroceryItems.FindAsync(id);
            if (groceryItem == null) return NotFound();
            ViewBag.Categories = new SelectList(Enum.GetValues(typeof(GroceryCategory)));
            return View(groceryItem);
        }

        // POST: Grocery/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, GroceryItem groceryItem)
        {
            if (id != groceryItem.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(groceryItem);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.GroceryItems.Any(e => e.Id == groceryItem.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(List));
            }
            else
            {
                 var errors = ModelState.Values.SelectMany(v => v.Errors);
            }
            return View(groceryItem);
           //return Ok(groceryItem.Id);
        }

        // GET: Grocery/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var groceryItem = await _context.GroceryItems.FirstOrDefaultAsync(m => m.Id == id);
            if (groceryItem == null) return NotFound();

            return View(groceryItem);
        }

        // POST: Grocery/Delete/5
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var groceryItem = await _context.GroceryItems.FindAsync(id);
            _context.GroceryItems.Remove(groceryItem);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(List));
        }
      [HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> TogglePurchaseStatus(int id)
{
    var groceryItem = await _context.GroceryItems.FindAsync(id);
    if (groceryItem == null)
    {
        return NotFound();
    }

    groceryItem.IsPurchased= !groceryItem.IsPurchased;
    _context.Update(groceryItem);
    await _context.SaveChangesAsync();

    return RedirectToAction(nameof(List));
}

    }
}
