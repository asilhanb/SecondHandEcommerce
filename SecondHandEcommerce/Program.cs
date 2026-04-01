using Microsoft.EntityFrameworkCore;
using SecondHandEcommerce.Data;
using SecondHandEcommerce.Models;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// 1. Veritabaný Baðlantýsý
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// 2. Identity (Kullanýcý Yönetimi) Ayarlarý
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = false; // Test için basit þifreler
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// MVC Servisleri
builder.Services.AddControllersWithViews();

var app = builder.Build();

// ... (Geri kalan standart kodlar: HttpsRedirection, StaticFiles, Routing vb.)

app.UseAuthentication(); // Kimlik doðrulama (mutlaka UseAuthorization'dan önce)
app.UseAuthorization();  // Yetkilendirme

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


// ... diðer kodlar ...

// Veritabaný Seeding Ýþlemi
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await DbSeeder.SeedRolesAndAdminAsync(services);
}

app.Run();

app.Run();