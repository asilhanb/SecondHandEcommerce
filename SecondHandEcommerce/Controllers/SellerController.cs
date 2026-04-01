/*
 * Proje: SecondHand E-Ticaret Sistemi (BTBS420 Projesi)
 * Geliştiriciler: Asilhan Boynukısa & Samet Arda Daştan
 * Modül: Satıcı Paneli Yönetimi (SellerController)
 * Açıklama: Satıcıların ürünlerini ve gelen siparişlerini yönetmesini sağlayan kontrolcü.
 */

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecondHandEcommerce.Data;
using SecondHandEcommerce.Models;
using System.Linq;
using System.Threading.Tasks;

namespace SecondHandEcommerce.Controllers
{
    // [Authorize(Roles = "Seller")]: Sadece 'Seller' (Satıcı) rolündeki kullanıcılar erişebilir.
    [Authorize(Roles = "Seller")]
    public class SellerController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public SellerController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // --- GELEN SİPARİŞLER ---

        // Satıcıya ait ürünleri içeren sipariş kalemlerini listeler.
        // Geliştirici: Samet Arda Daştan
        public async Task<IActionResult> IncomingOrders()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            // OrderItems tablosundan, sadece bu satıcının sattığı ürünleri filtreliyoruz.
            // İlişkili tabloları (Product, Order, Order.User) da dahil (Include) ediyoruz.
            var sales = await _context.OrderItems
                .Include(oi => oi.Product)
                .Include(oi => oi.Order)
                .ThenInclude(o => o.User) // Satın alan kişiyi görmek için.
                .Where(oi => oi.Product.SellerId == user.Id)
                .OrderByDescending(oi => oi.Order.OrderDate)
                .ToListAsync();

            return View(sales);
        }

        // Sipariş kaleminin (ürünün) kargo/teslimat durumunu günceller.
        // Geliştirici: Asilhan Boynukısa
        [HttpPost]
        public async Task<IActionResult> UpdateItemStatus(int id, string status)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            var orderItem = await _context.OrderItems
                .Include(oi => oi.Product)
                .FirstOrDefaultAsync(oi => oi.Id == id);

            if (orderItem == null)
            {
                return NotFound();
            }

            // Güvenlik Kontrolü: İşlem yapan kişi gerçekten bu ürünün satıcısı mı?
            if (orderItem.Product.SellerId != user.Id)
            {
                return Forbid(); // Yetkisiz işlem
            }

            // Durumu güncelle
            orderItem.Status = status;
            await _context.SaveChangesAsync();

            // --- SİPARİŞ GENEL DURUMUNU SENKRONİZE ETME ALGORİTMASI ---
            // Açıklama: Bir siparişin içinde farklı satıcılardan ürünler olabilir.
            // Bu yüzden "Ana Sipariş Durumu" (Order.OrderStatus), içerdiği TÜM kalemlerin durumuna göre belirlenir.

            var orderId = orderItem.OrderId;
            var allItemsInOrder = await _context.OrderItems
                .Where(oi => oi.OrderId == orderId)
                .ToListAsync();

            var parentOrder = await _context.Orders.FindAsync(orderId);
            if (parentOrder != null)
            {
                // 1. Tüm ürünler "Teslim Edildi" ise -> Sipariş Tamamlandı.
                if (allItemsInOrder.All(i => i.Status == "Teslim Edildi"))
                {
                    parentOrder.OrderStatus = "Teslim Edildi";
                }
                // 2. Tüm ürünler "İptal Edildi" ise -> Sipariş İptal.
                else if (allItemsInOrder.All(i => i.Status == "İptal Edildi"))
                {
                    parentOrder.OrderStatus = "İptal Edildi";
                }
                // 3. En az bir ürün "Kargoya Verildi" ise -> Sipariş Kargoda.
                else if (allItemsInOrder.Any(i => i.Status == "Kargoya Verildi"))
                {
                    parentOrder.OrderStatus = "Kargoya Verildi";
                }
                // 4. En az bir ürün "Hazırlanıyor" ise -> Sipariş Hazırlanıyor.
                else if (allItemsInOrder.Any(i => i.Status == "Hazırlanıyor"))
                {
                    parentOrder.OrderStatus = "Hazırlanıyor";
                }
                
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("IncomingOrders");
        }

        // --- ÜRÜNLERİM (MAĞAZA STOK YÖNETİMİ) ---

        // Satıcının kendi eklediği ürünleri listeler.
        public async Task<IActionResult> MyProducts()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            var products = await _context.Products
                .Include(p => p.Category)
                .Where(p => p.SellerId == user.Id)
                .OrderByDescending(p => p.CreatedDate)
                .ToListAsync();

            return View(products);
        }

        // Ürünün satış durumunu (Satıldı / Satışta) değiştirir.
        [HttpPost]
        public async Task<IActionResult> ToggleProductStatus(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
            
            if (product == null) return NotFound();
            // Başkasının ürününü değiştirmeyi engelle.
            if (product.SellerId != user.Id) return Forbid();

            // Durumu tersine çevir (True ise False, False ise True yap).
            product.IsSold = !product.IsSold;
            
            await _context.SaveChangesAsync();
            return RedirectToAction("MyProducts");
        }
    }
}
