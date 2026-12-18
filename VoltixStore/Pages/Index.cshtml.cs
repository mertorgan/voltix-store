using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using VoltixStore.Data;
using VoltixStore.Models;

namespace VoltixStore.Pages
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public List<Product> FeaturedProducts { get; set; } = new();
        public List<Product> BestSellers { get; set; } = new();

        public async Task OnGetAsync()
        {
            FeaturedProducts = await _context.Products
                .Include(p => p.Category)
                .OrderByDescending(p => p.Id)
                .Take(6)
                .ToListAsync();

            var topProductIds = await _context.OrderDetails
                .GroupBy(od => od.ProductId)
                .Select(g => new { ProductId = g.Key, TotalSold = g.Sum(x => x.Quantity) })
                .OrderByDescending(x => x.TotalSold)
                .Take(4)
                .Select(x => x.ProductId)
                .ToListAsync();

            if (topProductIds.Any())
            {
                var products = await _context.Products
                    .Include(p => p.Category)
                    .Where(p => topProductIds.Contains(p.Id))
                    .ToListAsync();

                BestSellers = topProductIds
                    .Select(id => products.FirstOrDefault(p => p.Id == id))
                    .Where(p => p != null)
                    .Cast<Product>()
                    .ToList();
            }
        }
    }
}