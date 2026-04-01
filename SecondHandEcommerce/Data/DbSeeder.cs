using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SecondHandEcommerce.Models;
using System;
using System.Linq;

namespace SecondHandEcommerce.Data
{
    public static class DbSeeder
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider service)
        {
            var userManager = service.GetService<UserManager<ApplicationUser>>();
            var roleManager = service.GetService<RoleManager<IdentityRole>>();
            var context = service.GetService<ApplicationDbContext>();

            // 1. Rolleri Ekle
            string[] roleNames = { "Admin", "Seller", "Buyer" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // 2. Admin Kullanıcısı Ekle
            var adminUser = new ApplicationUser
            {
                UserName = "admin@eticaret.com",
                Email = "admin@eticaret.com",
                FirstName = "Sistem",
                LastName = "Admin",
                EmailConfirmed = true
            };

            if (await userManager.FindByEmailAsync(adminUser.Email) == null)
            {
                await userManager.CreateAsync(adminUser, "Admin123!");
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }

            // --- TEMİZLİK: Admin'in eski ürünlerini temizle ---
             var admin = await userManager.FindByEmailAsync("admin@eticaret.com");
            if (admin != null)
            {
                var adminProducts = context.Products.Where(p => p.SellerId == admin.Id).ToList();
                if (adminProducts.Any())
                {
                    foreach (var product in adminProducts)
                    {
                        var orderItems = context.OrderItems.Where(oi => oi.ProductId == product.Id).ToList();
                        context.OrderItems.RemoveRange(orderItems);
                        var favored = context.Favorites.Where(f => f.ProductId == product.Id).ToList();
                        context.Favorites.RemoveRange(favored);
                    }
                    context.Products.RemoveRange(adminProducts);
                    await context.SaveChangesAsync();
                }
            }


            // Yeni Kullanıcılar
            var asilhan = new ApplicationUser
            {
                UserName = "asilhan@eticaret.com",
                Email = "asilhan@eticaret.com",
                FirstName = "Asilhan",
                LastName = "Boynukısa",
                EmailConfirmed = true
            };
             if (await userManager.FindByEmailAsync(asilhan.Email) == null)
            {
                await userManager.CreateAsync(asilhan, "Password123!");
                await userManager.AddToRoleAsync(asilhan, "Buyer");
            }

            var samet = new ApplicationUser
            {
                UserName = "samet@eticaret.com",
                Email = "samet@eticaret.com",
                FirstName = "Samet Arda",
                LastName = "Daştan",
                EmailConfirmed = true
            };
            var sametUser = await userManager.FindByEmailAsync(samet.Email);
            if (sametUser == null)
            {
                await userManager.CreateAsync(samet, "Password123!");
                await userManager.AddToRoleAsync(samet, "Seller");
            }
            sametUser = await userManager.FindByEmailAsync(samet.Email);

            var seyda = new ApplicationUser
            {
                UserName = "seyda@eticaret.com",
                Email = "seyda@eticaret.com",
                FirstName = "Şeyda",
                LastName = "Yılmaz",
                EmailConfirmed = true
            };
            var seydaUser = await userManager.FindByEmailAsync(seyda.Email);
             if (seydaUser == null)
            {
                await userManager.CreateAsync(seyda, "Password123!");
                await userManager.AddToRoleAsync(seyda, "Seller");
            }
            seydaUser = await userManager.FindByEmailAsync(seyda.Email);


            // Kategoriler
             if (!context.Categories.Any()) 
            {
                context.Categories.AddRange(
                    new Category { Name = "Elektronik", Description = "Telefon, Bilgisayar vb." },
                    new Category { Name = "Giyim", Description = "Kadın, Erkek, Çocuk Giyim" },
                    new Category { Name = "Ev & Mobilya", Description = "Mobilya ve Dekorasyon" },
                    new Category { Name = "Kitap & Hobi", Description = "Kitaplar ve Hobi Ürünleri" }
                );
                await context.SaveChangesAsync();
            }

            // --- ÜRÜNLERİ EKLE ---
            if (sametUser != null && seydaUser != null)
            {
                var sellers = new[] { sametUser.Id, seydaUser.Id };
                var random = new Random();
                
                var catElektronik = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Elektronik");
                var catGiyim = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Giyim");
                var catEv = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Ev & Mobilya");
                var catHobi = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Kitap & Hobi");

                // Genel Katalog
                if (!await context.Products.AnyAsync(p => p.Name == "MacBook Pro M2"))
                {
                    var products = new List<Product>();

                     if (catElektronik != null)
                    {
                        products.Add(new Product { Name = "MacBook Pro M2", Description = "Az kullanılmış, temiz cihaz.", Price = 45000m, ImageUrl = "https://images.unsplash.com/photo-1517336714731-489689fd1ca8?q=80&w=1000&auto=format&fit=crop", CategoryId = catElektronik.Id, SellerId = sellers[random.Next(sellers.Length)], CreatedDate = DateTime.Now });
                         products.Add(new Product { Name = "iPhone 13 128GB", Description = "Kutulu faturalı.", Price = 32500m, ImageUrl = "https://images.unsplash.com/photo-1632661674596-df8be070a5c5?q=80&w=1000&auto=format&fit=crop", CategoryId = catElektronik.Id, SellerId = sellers[random.Next(sellers.Length)], CreatedDate = DateTime.Now });
                    }
                    if (catGiyim != null)
                    {
                         products.Add(new Product { Name = "Vintage Deri Ceket", Description = "Hakiki deri.", Price = 2500m, ImageUrl = "https://images.unsplash.com/photo-1551028919-ac66c5f8b955?q=80&w=1000&auto=format&fit=crop", CategoryId = catGiyim.Id, SellerId = sellers[random.Next(sellers.Length)], CreatedDate = DateTime.Now });
                    }
                    if (catHobi != null)
                    {
                        products.Add(new Product { Name = "Akustik Gitar", Description = "Başlangıç seviyesi.", Price = 3500m, ImageUrl = "https://images.unsplash.com/photo-1510915361894-db8b60106cb1?q=80&w=1000&auto=format&fit=crop", CategoryId = catHobi.Id, SellerId = sellers[random.Next(sellers.Length)], CreatedDate = DateTime.Now });
                    }

                    if (products.Any())
                    {
                        context.Products.AddRange(products);
                        await context.SaveChangesAsync();
                    }
                }

                // Samet Özel
                 if (!await context.Products.AnyAsync(p => p.Name == "Samsung Odyssey Oyuncu Monitörü"))
                {
                    var sametsProducts = new List<Product>();
                     if (catElektronik != null)
                    {
                        sametsProducts.Add(new Product { Name = "Samsung Odyssey Oyuncu Monitörü", Description = "27 inç, 165Hz.", Price = 8500m, ImageUrl = "https://images.unsplash.com/photo-1527443224154-c4a3942d3acf?q=80&w=1000&auto=format&fit=crop", CategoryId = catElektronik.Id, SellerId = sametUser.Id, CreatedDate = DateTime.Now });
                        sametsProducts.Add(new Product { Name = "Apple Watch Series 8", Description = "45mm.", Price = 14000m, ImageUrl = "https://images.unsplash.com/photo-1546868871-7041f2a55e12?q=80&w=1000&auto=format&fit=crop", CategoryId = catElektronik.Id, SellerId = sametUser.Id, CreatedDate = DateTime.Now });
                    }
                    if (catHobi != null)
                    {
                        sametsProducts.Add(new Product { Name = "DJI Mini Drone", Description = "4K video.", Price = 22500m, ImageUrl = "https://images.unsplash.com/photo-1473968512647-3e447244af8f?q=80&w=1000&auto=format&fit=crop", CategoryId = catHobi.Id, SellerId = sametUser.Id, CreatedDate = DateTime.Now });
                    }
                    if (sametsProducts.Any())
                    {
                         context.Products.AddRange(sametsProducts);
                        await context.SaveChangesAsync();
                    }
                }
            }
        }
    }
}