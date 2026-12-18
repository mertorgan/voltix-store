using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using VoltixStore.Data;
using VoltixStore.Helpers;
using VoltixStore.Models;

namespace VoltixStore.Pages.Orders
{
    [Authorize]
    public class CheckoutModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private const string CartSessionKey = "Cart";

        public CheckoutModel(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public List<CartItem> CartItems { get; set; } = new();
        public decimal GrandTotal => CartItems.Sum(x => x.Total);

        [BindProperty]
        [Required(ErrorMessage = "Teslimat adresi boş bırakılamaz.")]
        [StringLength(300, MinimumLength = 10, ErrorMessage = "Lütfen en az 10 karakterlik geçerli bir adres giriniz.")]
        public string ShippingAddress { get; set; } = string.Empty;

        public IActionResult OnGet()
        {
            CartItems = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CartSessionKey) ?? new List<CartItem>();
            if (!CartItems.Any())
            {
                TempData["Error"] = "Sepetiniz boş olduğu için sipariş oluşturamazsınız.";
                return RedirectToPage("/Cart/Index");
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            CartItems = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CartSessionKey) ?? new List<CartItem>();
            if (!CartItems.Any())
            {
                TempData["Error"] = "Sepetiniz boş.";
                return RedirectToPage("/Cart/Index");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToPage("/Account/Login");
            }

            foreach (var item in CartItems)
            {
                var dbProduct = await _context.Products.FindAsync(item.ProductId);
                if (dbProduct == null || dbProduct.Stock < item.Quantity)
                {
                    TempData["Error"] = $"'{item.ProductName}' ürünü için yeterli stok kalmadı (Mevcut: {dbProduct?.Stock ?? 0}). Lütfen sepetinizi güncelleyin.";
                    return RedirectToPage("/Cart/Index");
                }
            }

            var order = new Order
            {
                UserId = user.Id,
                OrderDate = DateTime.Now,
                ShippingAddress = ShippingAddress,
                TotalAmount = GrandTotal,
                Status = "Sipariş Alındı",
                OrderDetails = new List<OrderDetail>()
            };

            foreach (var item in CartItems)
            {
                var dbProduct = await _context.Products.FindAsync(item.ProductId);
                if (dbProduct != null)
                {
                    dbProduct.Stock -= item.Quantity;

                    order.OrderDetails.Add(new OrderDetail
                    {
                        ProductId = dbProduct.Id,
                        Quantity = item.Quantity,
                        UnitPrice = dbProduct.Price
                    });
                }
            }

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            HttpContext.Session.Remove(CartSessionKey);
            TempData["Success"] = $"Siparişiniz (#{order.Id}) başarıyla oluşturuldu!";
            return RedirectToPage("/Orders/Index");
        }
    }
}