/*
 * Proje: SecondHand E-Ticaret Sistemi (BTBS420 Projesi)
 * Geliştiriciler: Asilhan Boynukısa & Samet Arda Daştan
 * Modül: Hesap Yönetimi (AccountController)
 * Açıklama: Kullanıcı kayıt, giriş, çıkış ve profil güncelleme işlemlerini yönetir.
 */

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SecondHandEcommerce.Models;
using SecondHandEcommerce.Models.ViewModels;

namespace SecondHandEcommerce.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        // Yapıcı Metot (Constructor)
        // Bağımlılık Enjeksiyonu (DI) ile Identity servislerini alıyoruz.
        // Geliştirici: Asilhan Boynukısa
        public AccountController(UserManager<ApplicationUser> userManager,
                                 SignInManager<ApplicationUser> signInManager,
                                 RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
        }

        // --- REGISTER (KAYIT) İŞLEMLERİ ---

        // Kayıt sayfasını görüntüler.
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // Kayıt formundan gelen verileri işler.
        // Geliştirici: Samet Arda Daştan
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new ApplicationUser
                {
                    UserName = model.Email, // Kullanıcı adı olarak E-posta adresini kullanmayı tercih ettik.
                    Email = model.Email,
                    FirstName = model.FirstName,
                    LastName = model.LastName
                };

                // Yeni kullanıcıyı oluştur.
                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    // Rol Atama İşlemi
                    // Güvenlik Önlemi: Admin rolü buradan verilmez, sadece Alıcı (Buyer) ve Satıcı (Seller).
                    if (!string.IsNullOrEmpty(model.UserRole) &&
                       (model.UserRole == "Buyer" || model.UserRole == "Seller"))
                    {
                        await _userManager.AddToRoleAsync(user, model.UserRole);
                    }
                    else
                    {
                        // Varsayılan olarak 'Buyer' (Alıcı) rolü atanır.
                        await _userManager.AddToRoleAsync(user, "Buyer");
                    }

                    // Kayıt sonrası otomatik giriş yap.
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("Index", "Home");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }
            return View(model);
        }

        // --- LOGIN (GİRİŞ) İŞLEMLERİ ---

        // Giriş sayfasını görüntüler.
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // Kullanıcı giriş bilgilerini doğrular.
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Identity kütüphanesi ile şifre kontrolü yapılır.
                var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, false);

                if (result.Succeeded)
                {
                    return RedirectToAction("Index", "Home");
                }
                ModelState.AddModelError("", "E-posta veya şifre hatalı.");
            }
            return View(model);
        }

        // --- FORGOT PASSWORD (ŞİFRE SIFIRLAMA) ---
        // Şifre sıfırlama sayfasını görüntüler.
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        // Şifre sıfırlama talebini işler.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                // Güvenlik: Kullanıcı bulunamazsa bile "E-posta gönderildi" gibi davranılır (User Enumeration saldırısını önlemek için).
                if (user == null || !(await _userManager.IsEmailConfirmedAsync(user)))
                {
                    return RedirectToAction("ForgotPasswordConfirmation");
                }

                // Normalde burada e-posta gönderim servisi çalışır.
                return RedirectToAction("ForgotPasswordConfirmation");
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult ForgotPasswordConfirmation()
        {
            return View();
        }

        // --- LOGOUT (ÇIKIŞ) ---
        // Oturumu sonlandırır.
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        // --- PROFİL YÖNETİMİ ---
        
        // Profil güncelleme sayfasını görüntüler.
        // Geliştirici: Asilhan Boynukısa
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login");

            var model = new ProfileViewModel
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                PhoneNumber = user.PhoneNumber
            };

            return View(model);
        }

        // Profil bilgilerini günceller.
        [HttpPost]
        public async Task<IActionResult> Profile(ProfileViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login");

            // Kullanıcı bilgilerini güncelle
            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.PhoneNumber = model.PhoneNumber;

            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                // Eğer şifre alanı doluysa şifreyi de güncelle
                if (!string.IsNullOrEmpty(model.NewPassword))
                {
                    var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                    var passwordResult = await _userManager.ResetPasswordAsync(user, token, model.NewPassword);
                    if (!passwordResult.Succeeded)
                    {
                         foreach (var error in passwordResult.Errors)
                        {
                            ModelState.AddModelError("", error.Description);
                        }
                        return View(model);
                    }
                }

                TempData["SuccessMessage"] = "Profil bilgileriniz başarıyla güncellendi.";
                return RedirectToAction("Profile");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return View(model);
        }
    }
}