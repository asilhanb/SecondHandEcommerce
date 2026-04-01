/*
 * Proje: SecondHand E-Ticaret Sistemi (BTBS420 Projesi)
 * Geliştiriciler: Asilhan Boynukısa & Samet Arda Daştan
 * Modül: Sepet ve Sipariş Yönetimi (CartController)
 * Açıklama: Kullanıcıların ürünleri sepete eklemesi, silmesi ve sipariş oluşturması işlemlerini yönetir.
 */

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecondHandEcommerce.Data;
using SecondHandEcommerce.Models;
using System.Security.Claims;

namespace SecondHandEcommerce.Controllers
{
    // [Authorize]: Bu controller'daki tüm işlemleri sadece giriş yapmış kullanıcılar gerçekleştirebilir.
    [Authorize]
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        // Yapıcı Metot (Constructor)
        // Veritabanı ve Kullanıcı servisleri enjekte edilir.
        public CartController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // --- 1. SEPET LİSTELEME ---
        
        // Kullanıcının mevcut sepetini ve içindeki ürünleri görüntüler.
        // Geliştirici: Samet Arda Daştan
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Kullanıcının sepetini, ürün detayları ve ilişkili ürün bilgileriyle (Fiyat, Resim vb.) birlikte veritabanından çeker.
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            // Eğer kullanıcının henüz bir sepeti yoksa, boş bir sepet modeli oluşturup View'a göndeririz.
            if (cart == null)
            {
                cart = new Cart();
            }

            return View(cart);
        }

        // --- 2. SEPETE ÜRÜN EKLEME ---

        // Seçilen ürünü kullanıcının sepetine ekler.
        // Geliştirici: Asilhan Boynukısa
        public async Task<IActionResult> AddToCart(int productId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Kullanıcının aktif sepetini kontrol et.
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            // Sepet hiç yoksa veritabanında yeni bir sepet kaydı oluştur.
            if (cart == null)
            {
                cart = new Cart { UserId = userId };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            // Eklenmek istenen ürün zaten sepette var mı?
            var cartItem = cart.CartItems.FirstOrDefault(ci => ci.ProductId == productId);

            if (cartItem != null)
            {
                // İş kuralı: İkinci el ürünlerde stok genellikle 1 adettir.
                // Bu yüzden aynı üründen birden fazla eklenmesine izin vermiyoruz veya miktar artırmıyoruz.
                // Gerekirse burada kullanıcıya uyarı mesajı (Toastr) gönderilebilir.
            }
            else
            {
                // Ürün sepette yoksa yeni bir satır (CartItem) olarak ekle.
                cartItem = new CartItem
                {
                    CartId = cart.Id,
                    ProductId = productId,
                    Quantity = 1 // Varsayılan adet
                };
                _context.CartItems.Add(cartItem);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }

        // --- 3. SEPETTEN ÜRÜN SİLME ---

        // Sepetteki belirli bir ürünü kaldırır.
        public async Task<IActionResult> RemoveFromCart(int cartItemId)
        {
            var cartItem = await _context.CartItems.FindAsync(cartItemId);

            if (cartItem != null)
            {
                _context.CartItems.Remove(cartItem);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }

        // --- 4. ÖDEME (CHECKOUT) EKRANI ---

        // Ödeme sayfasını görüntüler.
        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null || !cart.CartItems.Any())
            {
                TempData["Error"] = "Sepetiniz boş, ödeme yapamazsınız.";
                return RedirectToAction("Index");
            }

            var viewModel = new SecondHandEcommerce.Models.ViewModels.CheckoutViewModel
            {
                Cart = cart
            };

            return View(viewModel);
        }

        // Ödeme işlemini tamamlar ve siparişi oluşturur.
        // Geliştirici: Samet Arda Daştan
        [HttpPost]
        public async Task<IActionResult> Checkout(SecondHandEcommerce.Models.ViewModels.CheckoutViewModel model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            // Sepet verisini tekrar çek (Güvenlik ve tutarlılık için).
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null || !cart.CartItems.Any())
            {
                ModelState.AddModelError("", "Sepetiniz boş.");
                return RedirectToAction("Index");
            }

            if (!ModelState.IsValid)
            {
                model.Cart = cart;
                return View(model);
            }

            // A. Sipariş Kaydı Oluşturma (Order)
            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.Now,
                TotalPrice = cart.CartItems.Sum(i => i.Quantity * i.Product.Price),
                OrderStatus = "Hazırlanıyor",
                
                // Adres ve İletişim Bilgileri
                AddressTitle = "Teslimat Adresi", // Sabit başlık veya formdan alınabilir
                AddressLine1 = model.Address,
                City = model.City,
                District = "Merkez", // Geliştirilebilir: İlçe seçimi eklenebilir
                PostalCode = "34000",
                PhoneNumber = model.Phone,
                AddressLine2 = ""
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // B. Sipariş Kalemlerini Oluşturma (OrderItem)
            foreach (var item in cart.CartItems)
            {
                var orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    Price = item.Product.Price
                };
                _context.OrderItems.Add(orderItem);

                // Not: Ürün satıldı (IsSold) işaretlemesini ödeme onayı alındıktan sonra yapmak daha doğrudur.
                // Şimdilik sipariş oluşturulduğu an bu işlemi yapmıyoruz, satıcı onaylayabilir.
            }

            // C. Sepeti Temizleme
            _context.CartItems.RemoveRange(cart.CartItems);
            
            await _context.SaveChangesAsync();

            // Başarılı sipariş sonrası onay sayfasına yönlendir.
            return RedirectToAction("OrderConfirmation", new { orderId = order.Id });
        }

        // Sipariş onay ekranını görüntüler.
        public async Task<IActionResult> OrderConfirmation(int orderId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            // Sadece ilgili kullanıcıya ait siparişi getirir.
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }
    }
}