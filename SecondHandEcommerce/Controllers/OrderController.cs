using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecondHandEcommerce.Data;
using SecondHandEcommerce.Models;
using System.Security.Claims;

namespace SecondHandEcommerce.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        // --- CHECKOUT SAYFASI (GET) ---
        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Kullanıcının sepetini getir
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                .ThenInclude(p => p.Seller)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null || !cart.CartItems.Any())
            {
                return RedirectToAction("Index", "Cart"); // Sepet boşsa geri dön
            }

            return View(cart);
        }

        // --- SİPARİŞİ TAMAMLA (CHECKOUT POST) ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(string addressTitle, string addressLine1, string addressLine2, string city, string district, string postalCode, string phoneNumber)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // 1. Kullanıcının sepetini getir
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null || !cart.CartItems.Any())
            {
                return RedirectToAction("Index", "Cart"); // Sepet boşsa geri dön
            }

            // Manual validation
            if (string.IsNullOrWhiteSpace(addressTitle) || 
                string.IsNullOrWhiteSpace(addressLine1) || 
                string.IsNullOrWhiteSpace(city) || 
                string.IsNullOrWhiteSpace(district) || 
                string.IsNullOrWhiteSpace(postalCode) || 
                string.IsNullOrWhiteSpace(phoneNumber))
            {
                ModelState.AddModelError("", "Lütfen tüm gerekli alanları doldurun.");
                var cartWithProducts = await _context.Carts
                    .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Product)
                    .ThenInclude(p => p.Seller)
                    .FirstOrDefaultAsync(c => c.UserId == userId);
                return View(cartWithProducts);
            }

            // 2. Yeni Sipariş Oluştur
            var newOrder = new Order
            {
                UserId = userId,
                OrderDate = DateTime.Now,
                OrderStatus = "Onaylandı",
                TotalPrice = cart.CartItems.Sum(ci => ci.Product.Price),
                AddressTitle = addressTitle,
                AddressLine1 = addressLine1,
                AddressLine2 = addressLine2 ?? string.Empty,
                City = city,
                District = district,
                PostalCode = postalCode,
                PhoneNumber = phoneNumber,
                OrderItems = new List<OrderItem>()
            };

            // 3. Sepetteki her ürünü Sipariş Kalemine dönüştür
            foreach (var item in cart.CartItems)
            {
                // Kritik Nokta: İkinci el olduğu için ürün artık satılmıştır!
                item.Product.IsSold = true;
                item.Product.IsActive = false; // Artık vitrinde görünmesin

                var orderItem = new OrderItem
                {
                    ProductId = item.Product.Id,
                    Price = item.Product.Price // O günkü fiyatı kaydediyoruz
                };
                newOrder.OrderItems.Add(orderItem);
            }

            // 4. Siparişi Kaydet
            _context.Orders.Add(newOrder);

            // 5. Sepeti Boşalt (Veritabanından sepet kalemlerini sil)
            _context.CartItems.RemoveRange(cart.CartItems);

            await _context.SaveChangesAsync();

            // 6. Başarılı sayfasına yönlendir
            return RedirectToAction("OrderSuccess", new { id = newOrder.Id });
        }

        // --- SİPARİŞ BAŞARILI EKRANI ---
        public IActionResult OrderSuccess(int id)
        {
            return View(id);
        }

        // --- SİPARİŞ GEÇMİŞİM ---
        public async Task<IActionResult> MyOrders()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }
    }
}