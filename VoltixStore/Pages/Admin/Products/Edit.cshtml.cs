using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using VoltixStore.Data;
using VoltixStore.Models;

namespace VoltixStore.Pages.Admin.Products
{
    [Authorize(Roles = "Admin")]
    public class EditModel : PageModel
    {
        private readonly AppDbContext _context;

        public EditModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Product Product { get; set; } = new();

        public SelectList CategoryList { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            Product = product;
            CategoryList = new SelectList(_context.Categories.OrderBy(c => c.Name), "Id", "Name");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                CategoryList = new SelectList(_context.Categories.OrderBy(c => c.Name), "Id", "Name");
                return Page();
            }

            _context.Products.Update(Product);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Ürün güncellendi.";
            return RedirectToPage("/Admin/Products/Index");
        }
    }
}