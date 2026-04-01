/*
 * Proje: SecondHand E-Ticaret Sistemi (BTBS420 Projesi)
 * Geliştiriciler: Asilhan Boynukısa & Samet Arda Daştan
 * Modül: Veritabanı Bağlamı (ApplicationDbContext)
 * Açıklama: Entity Framework Core ile veritabanı tablolarının ve ilişkilerinin yapılandırıldığı sınıf.
 */

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SecondHandEcommerce.Models;

// IdentityDbContext: Kullanıcı ve Rol yönetimi tablolarını otomatik olarak dahil eder.
// Not: Bu sınıf projenin kök dizininde olduğu ve global erişildiği için namespace içine alınmamıştır.
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    // Yapıcı Metot
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // --- VERİTABANI TABLOLARI (DbSet) ---
    
    // Ürünler Tablosu
    public DbSet<Product> Products { get; set; }
    
    // Kategoriler Tablosu
    public DbSet<Category> Categories { get; set; }
    
    // Sepet İşlemleri
    public DbSet<Cart> Carts { get; set; }
    public DbSet<CartItem> CartItems { get; set; }
    
    // Sipariş Yönetimi
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    
    // Favoriler
    public DbSet<Favorite> Favorites { get; set; }

    // --- VERİTABANI AYARLARI (Fluent API) ---
    
    // Tablo ilişkileri ve kolon özellikleri burada yapılandırılır.
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder); // Identity tablolarının oluşması için ZORUNLUDUR.

        // 1. İlişki Ayarları: Silme Davranışları (Cascade Delete vs Restrict)
        // Açıklama: Bir ürün silindiğinde, geçmiş siparişlerdeki verisinin kaybolmaması için silme işlemi engellenir (Restrict).
        builder.Entity<OrderItem>()
            .HasOne(oi => oi.Product)
            .WithMany()
            .HasForeignKey(oi => oi.ProductId)
            .OnDelete(DeleteBehavior.Restrict); 

        // Benzer şekilde, favoriler tablosunda da döngüsel silme hatasını (Cycle) önlemek için Restrict kullanılır.
        builder.Entity<Favorite>()
            .HasOne(f => f.Product)
            .WithMany()
            .HasForeignKey(f => f.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        // 2. Veri Tipi Ayarları: Hassas Fiyat Bilgisi
        // Açıklama: Parasal değerler için 'decimal(18,2)' tipi belirlenerek SQL Server uyumluluğu sağlanır.
        builder.Entity<Product>()
            .Property(p => p.Price)
            .HasColumnType("decimal(18,2)");

        builder.Entity<OrderItem>()
            .Property(oi => oi.Price)
            .HasColumnType("decimal(18,2)");

        builder.Entity<Order>()
            .Property(o => o.TotalPrice)
            .HasColumnType("decimal(18,2)");
    }
}