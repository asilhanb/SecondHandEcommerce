using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecondHandEcommerce.Data;
using SecondHandEcommerce.Models;
using System.Security.Claims;

namespace SecondHandEcommerce.Controllers
{
    [Authorize]
    public class FavoriteController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FavoriteController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Favorilere Ekle
        [HttpPost]
        public async Task<IActionResult> AddToFavorites(int productId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Ürün var mı kontrol et
            var product = await _context.Products.FindAsync(productId);
            if (product == null)
            {
                return Json(new { success = false, message = "Ürün bulunamadı" });
            }

            // Zaten favorilerde var mı kontrol et
            var existingFavorite = await _context.Favorites
                .FirstOrDefaultAsync(f => f.UserId == userId && f.ProductId == productId);

            if (existingFavorite != null)
            {
                return Json(new { success = false, message = "Bu ürün zaten favorilerinizde" });
            }

            // Favorilere ekle
            var favorite = new Favorite
            {
                UserId = userId,
                ProductId = productId,
                AddedDate = DateTime.Now
            };

            _context.Favorites.Add(favorite);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Ürün favorilere eklendi" });
        }

        // Favorilerden Çıkar
        [HttpPost]
        public async Task<IActionResult> RemoveFromFavorites(int productId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var favorite = await _context.Favorites
                .FirstOrDefaultAsync(f => f.UserId == userId && f.ProductId == productId);

            if (favorite == null)
            {
                return Json(new { success = false, message = "Ürün favorilerinizde bulunamadı" });
            }

            _context.Favorites.Remove(favorite);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Ürün favorilerden çıkarıldı" });
        }

        // Kullanıcının favorilerini listele
        public async Task<IActionResult> MyFavorites()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var favorites = await _context.Favorites
                .Include(f => f.Product)
                    .ThenInclude(p => p.Category)
                .Include(f => f.Product)
                    .ThenInclude(p => p.Seller)
                .Where(f => f.UserId == userId)
                .Where(f => f.Product != null) // Silinmiş ürünleri filtrele
                .OrderByDescending(f => f.AddedDate)
                .ToListAsync();

            return View(favorites);
        }

        // Ürün favorilerde mi kontrol et (AJAX için)
        [HttpGet]
        public async Task<IActionResult> IsFavorite(int productId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var isFavorite = await _context.Favorites
                .AnyAsync(f => f.UserId == userId && f.ProductId == productId);

            return Json(new { isFavorite });
        }
    }
}

