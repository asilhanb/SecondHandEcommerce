/*
 * Proje: SecondHand E-Ticaret Sistemi (BTBS420 Projesi)
 * Geliştiriciler: Asilhan Boynukısa & Samet Arda Daştan
 * Modül: Yönetici Paneli (AdminController)
 * Açıklama: Sistem genelindeki kullanıcı, ürün, kategori ve sipariş yönetimini sağlar.
 */

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecondHandEcommerce.Data;
using SecondHandEcommerce.Models;

namespace SecondHandEcommerce.Controllers
{
    // [Authorize(Roles = "Admin")]: Bu Controller'a sadece 'Admin' rolüne sahip kullanıcılar erişebilir.
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        // Yapıcı Metot (Constructor)
        public AdminController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // --- 1. DASHBOARD (ÖZET EKRANI) ---
        
        // Admin ana sayfasını ve sistem istatistiklerini görüntüler.
        public async Task<IActionResult> Index()
        {
            // ViewBag ile basit istatistikleri arayüze taşıyoruz.
            // Toplam Satış Tutarı
            ViewBag.TotalSales = await _context.Orders.SumAsync(o => o.TotalPrice);
            // Toplam Kullanıcı Sayısı
            ViewBag.TotalUsers = await _userManager.Users.CountAsync();
            // Toplam Ürün Sayısı
            ViewBag.TotalProducts = await _context.Products.CountAsync();
            // Satıştaki (Aktif) Ürün Sayısı
            ViewBag.ActiveProducts = await _context.Products.CountAsync(p => !p.IsSold);

            // Son 10 Siparişi listele (En yeniden eskiye).
            var recentOrders = await _context.Orders
                .Include(o => o.User)
                .OrderByDescending(o => o.OrderDate)
                .Take(10)
                .ToListAsync();

            return View(recentOrders);
        }

        // --- 2. KULLANICI YÖNETİMİ ---

        // Sisteme kayıtlı tüm kullanıcıları listeler.
        public async Task<IActionResult> Users()
        {
            var users = await _userManager.Users.ToListAsync();
            // Rol listesini (Admin, Seller, Buyer) arayüzdeki dropdown için gönderiyoruz.
            ViewBag.Roles = await _context.Roles.ToListAsync();
            return View(users);
        }

        // Yeni bir kullanıcı oluşturur (Admin yetkisiyle).
        // Geliştirici: Samet Arda Daştan
        [HttpPost]
        public async Task<IActionResult> CreateUser(string email, string password, string firstName, string lastName, string role)
        {
            if (ModelState.IsValid)
            {
                var user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FirstName = firstName,
                    LastName = lastName,
                    EmailConfirmed = true // Admin tarafından eklendiği için doğrudan onaylı sayıyoruz.
                };

                var result = await _userManager.CreateAsync(user, password);

                if (result.Succeeded)
                {
                    // Belirtilen rolü atama veya varsayılan rol atama
                    if (!string.IsNullOrEmpty(role))
                    {
                        await _userManager.AddToRoleAsync(user, role);
                    }
                    else 
                    {
                        await _userManager.AddToRoleAsync(user, "Buyer");
                    }
                }
                else
                {
                    // Hata durumunda loglama yapılabilir.
                }
            }
            return RedirectToAction("Users");
        }

        // Mevcut kullanıcı bilgilerini günceller.
        [HttpPost]
        public async Task<IActionResult> EditUser(string id, string email, string firstName, string lastName, string role)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user != null)
            {
                user.Email = email;
                user.UserName = email; // Kullanıcı adı E-posta ile aynı tutuluyor.
                user.FirstName = firstName;
                user.LastName = lastName;

                // Mevcut rolleri temizle ve yeni seçilen rolü ata.
                var userRoles = await _userManager.GetRolesAsync(user);
                await _userManager.RemoveFromRolesAsync(user, userRoles);
                
                if (!string.IsNullOrEmpty(role))
                {
                    await _userManager.AddToRoleAsync(user, role);
                }

                await _userManager.UpdateAsync(user);
            }
            return RedirectToAction("Users");
        }

        // Kullanıcıyı ve ilişkili tüm verilerini siler.
        // Geliştirici: Asilhan Boynukısa
        [HttpPost]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user != null)
            {
                // Manuel Cascade Delete (İlişkili Veri Temizliği):
                // Entity Framework'te Cascade Delete her zaman otomatik çalışmayabilir veya cycle (döngü) oluşturabilir.
                // Bu yüzden güvenli silme işlemi için manuel temizlik yapıyoruz.
                
                // 1. Kullanıcının Satıcı Olduğu Durum: Ürünlerini Bul
                var userProducts = _context.Products.Where(p => p.SellerId == user.Id).ToList();
                if (userProducts.Any())
                {
                    foreach (var product in userProducts)
                    {
                        // Ürünle ilişkili sipariş kalemlerini sil
                        var orderItems = _context.OrderItems.Where(oi => oi.ProductId == product.Id).ToList();
                        _context.OrderItems.RemoveRange(orderItems);

                        // Ürünle ilişkili favorileri sil
                        var favorites = _context.Favorites.Where(f => f.ProductId == product.Id).ToList();
                        _context.Favorites.RemoveRange(favorites);
                    }
                    // Ürünlerin kendisini sil
                    _context.Products.RemoveRange(userProducts);
                }

                // 2. Kullanıcının Alıcı Olduğu Durum: Siparişlerini Bul
                var userOrders = _context.Orders.Where(o => o.UserId == user.Id).ToList();
                if (userOrders.Any())
                {
                    foreach (var order in userOrders)
                    {
                        var orderItems = _context.OrderItems.Where(oi => oi.OrderId == order.Id).ToList();
                        _context.OrderItems.RemoveRange(orderItems);
                    }
                    _context.Orders.RemoveRange(userOrders);
                }

                // 3. Kullanıcının Sepetini Sil
                var userCart = _context.Carts.FirstOrDefault(c => c.UserId == user.Id);
                if (userCart != null)
                {
                    var cartItems = _context.CartItems.Where(ci => ci.CartId == userCart.Id).ToList();
                    _context.CartItems.RemoveRange(cartItems);
                    _context.Carts.Remove(userCart);
                }

                // Değişiklikleri veritabanına yansıt
                await _context.SaveChangesAsync();
                
                // 4. Son olarak Kullanıcı Hesabını Sil
                await _userManager.DeleteAsync(user);
            }
            return RedirectToAction("Users");
        }

        // --- 3. KATEGORİ YÖNETİMİ ---

        // Kategorileri listeler.
        public async Task<IActionResult> Categories()
        {
             // Alt kategorileri de dahil ederek (Include) listeyi çekiyoruz.
            var categories = await _context.Categories
                .Include(c => c.ParentCategory)
                .OrderBy(c => c.ParentCategoryId) // Önce ana kategoriler
                .ThenBy(c => c.Name) // Sonra isme göre sırala
                .ToListAsync();
            return View(categories);
        }

        // Yeni kategori oluşturur.
        [HttpPost]
        public async Task<IActionResult> CreateCategory(string name, string description, int? parentCategoryId)
        {
            if (!string.IsNullOrEmpty(name))
            {
                var category = new Category 
                { 
                    Name = name, 
                    Description = description,
                    // Eğer 0 seçildiyse null olarak ata (Ana kategori demektir)
                    ParentCategoryId = parentCategoryId == 0 ? null : parentCategoryId 
                };
                _context.Categories.Add(category);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Categories");
        }

        // Kategori düzenler.
        [HttpPost]
        public async Task<IActionResult> EditCategory(int id, string name, string description, int? parentCategoryId)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category != null)
            {
                category.Name = name;
                category.Description = description;
                category.ParentCategoryId = parentCategoryId == 0 ? null : parentCategoryId;
                
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Categories");
        }

        // Kategori siler.
        [HttpPost]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category != null)
            {
                // Silinen kategorinin alt kategorileri varsa,
                // veritabanı tutarlılığı için onların Parent bilgisini temizliyoruz (NULL yapıyoruz).
                // Böylece alt kategoriler "Ana Kategori" statüsüne geçer, silinmezler.
                var subCategories = await _context.Categories.Where(c => c.ParentCategoryId == id).ToListAsync();
                foreach(var sub in subCategories)
                {
                    sub.ParentCategoryId = null; 
                }
                
                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Categories");
        }
    }
}