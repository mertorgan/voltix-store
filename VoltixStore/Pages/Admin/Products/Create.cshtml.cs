using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using VoltixStore.Data;
using VoltixStore.Models;

namespace VoltixStore.Pages.Admin.Products
{
    [Authorize(Roles = "Admin")]
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _context;

        public CreateModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Product Product { get; set; } = new();

        public SelectList CategoryList { get; set; } = default!;

        public void OnGet()
        {
            CategoryList = new SelectList(_context.Categories.OrderBy(c => c.Name), "Id", "Name");
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                CategoryList = new SelectList(_context.Categories.OrderBy(c => c.Name), "Id", "Name");
                return Page();
            }

            _context.Products.Add(Product);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Ürün başarıyla eklendi.";
            return RedirectToPage("/Admin/Products/Index");
        }
    }
}