using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using VoltixStore.Data;
using VoltixStore.Helpers;
using VoltixStore.Models;

namespace VoltixStore.Pages.Cart
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;
        private const string CartSessionKey = "Cart";

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public List<CartItem> CartItems { get; set; } = new();
        public decimal GrandTotal => CartItems.Sum(x => x.Total);
        public int TotalQuantity => CartItems.Sum(x => x.Quantity);

        public void OnGet()
        {
            CartItems = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CartSessionKey) ?? new List<CartItem>();
        }

        public async Task<IActionResult> OnPostAddAsync(int productId, int quantity = 1)
        {
            if (quantity < 1)
            {
                TempData["Error"] = "Geçersiz ürün adedi.";
                return RedirectToPage("/Products/Index");
            }

            var product = await _context.Products.FindAsync(productId);
            if (product == null)
            {
                TempData["Error"] = "Ürün bulunamadı.";
                return RedirectToPage("/Products/Index");
            }

            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CartSessionKey) ?? new List<CartItem>();
            var existingItem = cart.FirstOrDefault(x => x.ProductId == productId);
            var requestedTotal = (existingItem?.Quantity ?? 0) + quantity;

            if (requestedTotal > product.Stock)
            {
                TempData["Error"] = $"'{product.Name}' için yeterli stok yok. Maksimum {product.Stock} adet ekleyebilirsiniz.";
                return RedirectToPage("/Cart/Index");
            }

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    ImageUrl = product.ImageUrl,
                    Price = product.Price,
                    Quantity = quantity
                });
            }

            HttpContext.Session.SetObjectAsJson(CartSessionKey, cart);
            TempData["Success"] = $"'{product.Name}' sepete eklendi.";
            return RedirectToPage("/Cart/Index");
        }

        public async Task<IActionResult> OnPostIncreaseAsync(int productId)
        {
            var product = await _context.Products.FindAsync(productId);
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CartSessionKey) ?? new List<CartItem>();
            var item = cart.FirstOrDefault(x => x.ProductId == productId);

            if (product != null && item != null)
            {
                if (item.Quantity + 1 > product.Stock)
                {
                    TempData["Error"] = $"'{product.Name}' için maksimum stok miktarına ({product.Stock}) ulaştınız.";
                }
                else
                {
                    item.Quantity++;
                    HttpContext.Session.SetObjectAsJson(CartSessionKey, cart);
                }
            }

            return RedirectToPage("/Cart/Index");
        }

        public IActionResult OnPostDecreaseAsync(int productId)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CartSessionKey) ?? new List<CartItem>();
            var item = cart.FirstOrDefault(x => x.ProductId == productId);

            if (item != null)
            {
                if (item.Quantity > 1)
                {
                    item.Quantity--;
                }
                else
                {
                    cart.Remove(item);
                }
                HttpContext.Session.SetObjectAsJson(CartSessionKey, cart);
            }

            return RedirectToPage("/Cart/Index");
        }

        public IActionResult OnPostRemoveAsync(int productId)
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CartSessionKey) ?? new List<CartItem>();
            var item = cart.FirstOrDefault(x => x.ProductId == productId);

            if (item != null)
            {
                cart.Remove(item);
                HttpContext.Session.SetObjectAsJson(CartSessionKey, cart);
                TempData["Success"] = "Ürün sepetten çıkarıldı.";
            }

            return RedirectToPage("/Cart/Index");
        }
    }
}