/*
 * Proje: SecondHand E-Ticaret Sistemi (BTBS420 Projesi)
 * Geliştiriciler: Asilhan Boynukısa & Samet Arda Daştan
 * Modül: Ana Sayfa Yönetimi (HomeController)
 * Açıklama: Ana sayfa görünümü, ürün arama, filtreleme ve öne çıkan ürünlerin listelenmesini yönetir.
 */

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecondHandEcommerce.Data;
using SecondHandEcommerce.Models;
using System.Diagnostics;
using System.Collections.Generic;

namespace SecondHandEcommerce.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        // --- ANA SAYFA (VİTRİN) ---
        
        // Ürünleri listeler, arama ve filtreleme işlemlerini yapar.
        // Geliştirici: Samet Arda Daştan
        public IActionResult Index(string searchString, int? categoryId)
        {
            // 1. Kategorileri çek (Filtreleme menüsü için)
            var categories = _context.Categories.ToList();
            ViewBag.Categories = categories;

            // 2. Temel Sorgu: Sadece Aktif ve Satılmamış (Satışta olan) ürünleri getir.
            var products = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Seller)
                .Where(p => p.IsActive == true && p.IsSold == false);

            // 3. Kategori Filtreleme
            if (categoryId.HasValue && categoryId.Value > 0)
            {
                products = products.Where(p => p.CategoryId == categoryId.Value);
            }

            // 4. Arama Filtreleme (Ürün adı, açıklama veya kategori adı)
            if (!string.IsNullOrEmpty(searchString))
            {
                products = products.Where(p => p.Name.Contains(searchString) || 
                                               p.Description.Contains(searchString) || 
                                               (p.Category != null && p.Category.Name.Contains(searchString)));
            }

            // 5. Beğeni (Favori) Sayılarını Hesapla
            // Her ürünün kaç kişi tarafından favoriye eklendiğini bulup arayüze gönderiyoruz.
            var productIds = products.Select(p => p.Id).ToList();
            var favoriteCounts = _context.Favorites
                .Where(f => productIds.Contains(f.ProductId))
                .GroupBy(f => f.ProductId)
                .Select(g => new { ProductId = g.Key, Count = g.Count() })
                .ToDictionary(x => x.ProductId, x => x.Count);
            ViewBag.FavoriteCounts = favoriteCounts;

            // 6. Öne Çıkan Ürünler Algoritması
            // Eğer herhangi bir filtreleme (arama veya kategori) YOKSA, en son eklenen 8 ürünü "Öne Çıkanlar" olarak ayır.
            if (!categoryId.HasValue && string.IsNullOrEmpty(searchString))
            {
                var featuredProductsList = products.OrderByDescending(p => p.CreatedDate).Take(8).ToList();
                ViewBag.FeaturedProducts = featuredProductsList;
                
                // Öne çıkanları ana listeden çıkar (Tekrar göstermemek için).
                var featuredProductIds = featuredProductsList.Select(p => p.Id).ToList();
                products = products.Where(p => !featuredProductIds.Contains(p.Id));
            }
            else
            {
                // Arama yapıldıysa sadece sonuçları göster, öne çıkanları gizle.
                ViewBag.FeaturedProducts = new List<Product>();
            }

            // 7. Nihai listeyi tarihe göre (En yeni en üstte) sıralayıp View'a gönder.
            return View(products.OrderByDescending(p => p.CreatedDate).ToList());
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
