using Microsoft.AspNetCore.Identity;
using VoltixStore.Models;

namespace VoltixStore.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<AppDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            string[] roles = { "Admin", "User" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            var adminEmail = "admin@voltix.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                var newAdmin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "Voltix Yönetici",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(newAdmin, "Admin123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(newAdmin, "Admin");
                }
            }

            if (!context.Categories.Any())
            {
                var catLaptop = new Category { Name = "Laptop & Bilgisayar", Description = "Yüksek performanslı dizüstü bilgisayarlar ve iş istasyonları" };
                var catPhone = new Category { Name = "Akıllı Telefon", Description = "Yeni nesil amiral gemisi akıllı telefonlar" };
                var catAudio = new Category { Name = "Kulaklık & Ses", Description = "Gürültü engelleyici kulaklıklar ve stüdyo ses sistemleri" };
                var catGaming = new Category { Name = "Oyuncu Ekipmanları", Description = "Mekanik klavyeler, kablosuz oyuncu fareleri ve monitörler" };

                context.Categories.AddRange(catLaptop, catPhone, catAudio, catGaming);
                await context.SaveChangesAsync();

                context.Products.AddRange(
                    new Product
                    {
                        Name = "Voltix ProBook X16",
                        Description = "16 inç 2.5K 165Hz ekran, 32GB DDR5 RAM, 1TB NVMe SSD ve RTX 4070 ekran kartlı profesyonel dizüstü bilgisayar.",
                        Price = 54999.00m,
                        Stock = 12,
                        CategoryId = catLaptop.Id,
                        ImageUrl = "https://images.unsplash.com/photo-1517336714731-489689fd1ca8?auto=format&fit=crop&w=800&q=80"
                    },
                    new Product
                    {
                        Name = "Voltix AirSlim 14",
                        Description = "1.1 kg ultra hafif alüminyum kasa, 18 saat pil ömrü ve 16GB RAM ile taşınabilirlik odaklı ultrabook.",
                        Price = 32500.00m,
                        Stock = 20,
                        CategoryId = catLaptop.Id,
                        ImageUrl = "https://images.unsplash.com/photo-1496181133206-80ce9b88a853?auto=format&fit=crop&w=800&q=80"
                    },
                    new Product
                    {
                        Name = "NovaPhone 15 Ultra 256GB",
                        Description = "Titanyum çerçeve, 200MP periskop telefoto kamera ve 120Hz LTPO AMOLED ekranlı amiral gemisi telefon.",
                        Price = 48999.00m,
                        Stock = 15,
                        CategoryId = catPhone.Id,
                        ImageUrl = "https://images.unsplash.com/photo-1511707171634-5f897ff02aa9?auto=format&fit=crop&w=800&q=80"
                    },
                    new Product
                    {
                        Name = "SonicPulse ANC Kablosuz Kulaklık",
                        Description = "Hibrit aktif gürültü engelleme, 40 saat pil ömrü ve kayıpsız Hi-Res ses desteği sunan kulak üstü kulaklık.",
                        Price = 6499.00m,
                        Stock = 35,
                        CategoryId = catAudio.Id,
                        ImageUrl = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?auto=format&fit=crop&w=800&q=80"
                    },
                    new Product
                    {
                        Name = "Kortex K87 Mekanik Oyuncu Klavyesi",
                        Description = "Hot-swappable doğrusal switchler, alüminyum gövde ve özelleştirilebilir RGB aydınlatmalı TKL klavye.",
                        Price = 3299.00m,
                        Stock = 25,
                        CategoryId = catGaming.Id,
                        ImageUrl = "https://images.unsplash.com/photo-1587829741301-dc798b83add3?auto=format&fit=crop&w=800&q=80"
                    },
                    new Product
                    {
                        Name = "ViperStrike Kablosuz Oyuncu Mouse",
                        Description = "54 gram ultra hafif tasarım, 30.000 DPI optik sensör ve 8000Hz polling rate destekli e-spor faresi.",
                        Price = 2799.00m,
                        Stock = 30,
                        CategoryId = catGaming.Id,
                        ImageUrl = "https://images.unsplash.com/photo-1527814050087-3793815479db?auto=format&fit=crop&w=800&q=80"
                    }
                );
                await context.SaveChangesAsync();
            }
        }
    }
}