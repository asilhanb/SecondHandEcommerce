/*
 * Proje: SecondHand E-Ticaret Sistemi (BTBS420 Projesi)
 * Geliştiriciler: Asilhan Boynukısa & Samet Arda Daştan
 * Modül: Ürün Yönetimi ve Gösterimi (ProductController)
 * Açıklama: Ürünlerin listelenmesi, detaylarının görüntülenmesi, eklenmesi ve silinmesi işlemlerini yönetir.
 */

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SecondHandEcommerce.Data;
using SecondHandEcommerce.Models;
using System.Security.Claims;

namespace SecondHandEcommerce.Controllers
{
    // [Authorize]: Varsayılan olarak bu Controller'daki aksiyonlar için giriş yapılmış olması gerekir.
    // İstisnalar [AllowAnonymous] ile belirtilir.
    [Authorize]
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment; // Dosya (Resim) yükleme işlemleri için host ortam bilgisi.
        private readonly UserManager<ApplicationUser> _userManager;

        public ProductController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
            _userManager = userManager;
        }

        // --- 1. ÜRÜN DETAY SAYFASI ---
        
        // Ürün detaylarını (Resim, Fiyat, Satıcı Bilgisi vb.) görüntüler.
        // Herkes (Giriş yapmayanlar dahil) erişebilir.
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Performans için "Eager Loading" (Include) kullanarak ilişkili verileri (Kategori, Satıcı) tek sorguda çekiyoruz.
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Seller)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // --- 2. ÜRÜN EKLEME (GET) ---
        
        // Ürün ekleme formunu görüntüler.
        // Sadece 'Seller' (Satıcı) ve 'Admin' rollerine açıktır.
        [Authorize(Roles = "Seller,Admin")]
        public IActionResult Create()
        {
            // Kategorileri Dropdown listesine dolduruyoruz.
            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name");
            return View();
        }

        // --- 3. ÜRÜN KAYDETME (POST) ---
        
        // Formdan gelen ürün verilerini ve yüklenen resmi işleyip veritabanına kaydeder.
        // Geliştirici: Asilhan Boynukısa
        [HttpPost]
        [Authorize(Roles = "Seller,Admin")]
        [ValidateAntiForgeryToken] // CSRF saldırılarına karşı koruma sağlar.
        public async Task<IActionResult> Create(Product product, IFormFile imageFile)
        {
            // Giriş yapan kullanıcının ID'sini alıp ürüne 'Satıcı' olarak atıyoruz.
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            product.SellerId = userId;

             // Otomatik atanan değerler
            product.CreatedDate = DateTime.Now;
            product.IsActive = true;
            product.IsSold = false;

            // --- VALIDATION (Doğrulama) AYARLARI ---
            // Kod tarafında set ettiğimiz alanlar için ModelState hatası oluşmasını engelliyoruz.
            ModelState.Remove("Category");
            ModelState.Remove("Seller");
            ModelState.Remove("SellerId");
            ModelState.Remove("ImageUrl"); 

            if (ModelState.IsValid)
            {
                // Resim Yükleme İşlemi (File Upload)
                if (imageFile != null)
                {
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images/products");

                    // Klasör yoksa oluştur.
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    // Benzersiz dosya adı oluşturma (Çakışmaları önlemek için GUID kullanılır).
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + imageFile.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    // Dosyayı sunucuya kaydet.
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(fileStream);
                    }

                    // Veritabanına kaydedilecek yol (Path)
                    product.ImageUrl = "/images/products/" + uniqueFileName;
                }
                else
                {
                    // Resim yüklenmediyse varsayılan bir görsel ata.
                    product.ImageUrl = "/images/default-product.png";
                }

                _context.Add(product);
                await _context.SaveChangesAsync();

                return RedirectToAction("Index", "Home");
            }

            // Hata varsa formu tekrar doldurup göster (Kategori listesini yeniden gönder).
            ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name");
            return View(product);
        }

        // --- 4. SATICININ KENDİ ÜRÜNLERİ ---
        
        // Giriş yapan satıcının kendi ürünlerini listeler.
        [Authorize(Roles = "Seller,Admin")]
        public async Task<IActionResult> MyProducts()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var products = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.SellerId == userId) // Filtreleme: Sadece kendi ürünlerini getir.
                .OrderByDescending(p => p.CreatedDate)
                .ToListAsync();

            return View(products);
        }

        // --- 5. ÜRÜN SİLME ---

        // Ürünü siler.
        // Geliştirici: Samet Arda Daştan
        [HttpPost] 
        [Authorize(Roles = "Seller,Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            // GÜVENLİK KONTROLÜ:
            // Silmeye çalışan kişi, ürünün gerçek sahibi mi? (Veya Admin mi?)
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (product.SellerId != userId && !User.IsInRole("Admin"))
            {
                return Unauthorized(); // Yetkisiz Erişim: Başkasının ürününü silemezsiniz.
            }

            // Opsiyonel İş Kuralı: Satılmış ürünler silinemez.
            if (product.IsSold)
            {
                TempData["Error"] = "Satılmış ürünler silinemez.";
                return RedirectToAction(nameof(MyProducts));
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(MyProducts));
        }
    }
}