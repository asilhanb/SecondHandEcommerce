# 🛍️ SecondHandEcommerce - İkinci El E-Ticaret Platformu (Second Hand E-Commerce Platform)

<div align="center">
  <p><strong>Modern, Güvenilir ve Kapsamlı İkinci El Alışveriş Ortamı</strong></p>
  <p><em>Modern, Reliable, and Comprehensive Second-Hand Shopping Environment</em></p>

  [🇹🇷 Türkçe Çevirisi (Turkish)](#türkçe) &nbsp;&nbsp;&nbsp;|&nbsp;&nbsp;&nbsp; [🇬🇧 İngilizce Çevirisi (English)](#english)
</div>

<hr/>

<a name="türkçe"></a>
## 🇹🇷 Türkçe (Turkish)

### 1. 📖 Proje Açıklaması
**SecondHandEcommerce**, kullanıcıların güvenli bir şekilde ikinci el ürün alıp satabileceği, modern ve kapsamlı bir ASP.NET Core MVC tabanlı e-ticaret platformudur. Proje, sürdürülebilirlik bilincini destekleyen, çok kullanıcılı bir yapıda tasarlanmış olup **Alıcı (Buyer)**, **Satıcı (Seller)** ve **Yönetici (Admin)** olmak üzere üç temel rol üzerine kurulmuştur.

#### 👥 Rol Bazlı Özellikler:
*   **Alıcılar (Buyers):** Geniş ürün yelpazesi içinde arama yapabilir, beğendikleri ürünleri favorilerine (wishlist) ekleyebilir, ürünleri sepete ekleyebilir, güvenli satın alma sürecini tamamlayabilir ve geçmiş sipariş durumlarını takip edebilirler.
*   **Satıcılar (Sellers):** Kendi sanal mağazalarını yönetebilir, satışa sunacakları ürünleri detaylı bilgiler ve görsellerle listeleyebilir. Ayrıca gelen siparişlerin durumlarını (ör. "Hazırlanıyor", "Kargolandı", "Teslim Edildi") panel üzerinden güncelleyebilirler.
*   **Yöneticiler (Admins):** Tüm sistemi kuş bakışı izleyebilen en üst düzey yetkili hesaptır. Kullanıcı hesaplarını denetleyebilir, tüm ürünleri inceleyip yönetebilir, sistemdeki ürün kategorilerini düzenleyebilir ve güvenli bir alışveriş ortamı sağlamak için sisteme tam müdahale edebilirler.

#### 🎯 Projenin Amacı ve Teknik Katkısı
Artan sürdürülebilirlik bilinci ve günümüz ekonomik koşulları, Letgo, Dolap benzeri ikinci el alışveriş platformlarına olan ilgiyi devasa boyutlara taşımıştır. Bu proje konusu, gerçek dünyadaki bu somut ihtiyaca dijital bir çözüm üretmek amacıyla projelendirilmiştir.

Teknik açından; proje modern web geliştirme (Web Development) standartlarını benimsemektedir. **ASP.NET Core MVC** mimarisinin gücünü kullanarak; **Identity** kütüphanesi ile kullanıcı güvenliğini, **Entity Framework Core** ile gelişmiş veritabanı işlemlerini ve çok yönlü **Rol Bazlı Erişim Kontrolü (Role-Based Access Control - RBAC)** mekanizmalarını derinlemesine uygulamak için mükemmel bir vaka çalışması (case study) sunmaktadır.

### 2. 💻 Kullanılan Teknolojiler (Tech Stack)
Proje arka planı (Backend) ve ön yüzü (Frontend) Microsoft’un ve modern web ekosisteminin en güncel teknolojileri kullanılarak donatılmıştır:

*   **Backend Framework:** ASP.NET Core MVC (.NET 8.0)
*   **Programlama Dili:** C# 12
*   **Veritabanı (Database):** Microsoft SQL Server
*   **ORM (Nesne-İlişkisel Eşleme):** Entity Framework Core 8.0
*   **Kimlik Doğrulama & Güvenlik:** ASP.NET Core Identity (Şifreleme, yetkilendirme)
*   **Frontend Teknolojileri:**
    *   HTML5 & CSS3
    *   JavaScript & jQuery
    *   Bootstrap 5 (Responsive / Duyarlı ve modern arayüz tasarımı için)
    *   Toastr.js (Kullanıcı etkileşimleri ve anlık geri bildirimler için)
*   **Geliştirme Ortamı:** Visual Studio 2022

### 3. ✨ Temel Özellikler
*   🔑 **Güvenli Kimlik Yönetimi:** Üyelik işlemleri, şifre kurtarma ve "Admin, Seller, Buyer" rolleri ile güvenli sayfa erişimleri.
*   📦 **Gelişmiş Ürün Paneli:** Satıcıların ürün görselleriyle birlikte ürün detaylarını, fiyatlarını ve stoklarını yönetebilmesi.
*   🛒 **Akıcı Sepet ve Sipariş Süreci:** Karmaşadan uzak sepet işlemleri ve tek adımda güvenli sipariş oluşturma (Checkout) adımları.
*   ⭐ **Favoriler (Wishlist):** Kullanıcıların ilgilendikleri ürünleri daha sonra satın almak için pratik bir şekilde favorilerine kaydetme özelliği.
*   🛡️ **Geniş Çaplı Yönetici Paneli (Admin Dashboard):** Kategori yönetimi, kullanıcı denetimi ve sistemdeki tüm ilanların detaylı listelenmesi.
*   📱 **Tam Duyarlı Tasarım (Responsive Design):** Tüm cihaz ekranlarıyla (mobil telefon, tablet, masaüstü bilgisayar) kusursuz uyumlu, akıcı kullanıcı deneyimi.

### 4. 🖼️ Ekran Görüntüleri
*(Projenin özelliklerini gösteren ekran görüntülerini buraya ekleyebilirsiniz - Örn: `docs/screenshots/home.png`)*

### 5. 👨‍💻 Geliştiriciler & Akademik Bilgi
*   **Geliştiriciler (Developers):** Asilhan Boynukısa & Samet Arda Daştan
*   **Konum:** KKTC / Gazimağusa (TRNC / Famagusta)
*   **Ders Seçimi:** BTBS420 - Kurumsal Yazılım Mimarileri (Enterprise Software Architectures)

&copy; 2024 - 2026 Tüm Hakları Saklıdır.

<br/><br/>

<hr/>

<a name="english"></a>
## 🇬🇧 English

### 1. 📖 Project Description
**SecondHandEcommerce** is a modern, comprehensive, and fully responsive e-commerce platform built with ASP.NET Core MVC, allowing users to safely buy and sell second-hand products. Promoting sustainability and second-hand utilization, the system is designed with a multi-user architecture based on three primary roles: **Buyer**, **Seller**, and **Admin**.

#### 👥 Role-Based Features:
*   **Buyers:** Can browse through a wide range of available products, add items they are interested in to their favorites (wishlist), add products to their shopping cart, complete the checkout process seamlessly, and track the real-time status of their past orders.
*   **Sellers:** Empowered to create and manage their own virtual storefronts. They can list products for sale with detailed descriptions and images, manage their inventory, and update the status of the orders they receive (e.g., "Processing", "Shipped", "Delivered") through a dedicated control panel.
*   **Admins:** The overarching top-level authority that oversees the entire system. Admins can monitor and audit user accounts, review all active product listings, manage product categories across the system, and intervene when necessary to ensure a secure, rule-abiding, and reliable shopping environment.

#### 🎯 Project Goal and Technical Scope
The growing global awareness of sustainability and current economic factors have significantly increased the popularity of second-hand shopping platforms like Letgo and Depop. This project was carefully chosen to provide a digital engineering solution to this concrete, real-world demand.

From a technical perspective, the project strictly adopts modern web development standards. It leverages the raw power of the latest **ASP.NET Core MVC** architecture, utilizes the **Identity** framework for robust user authentication (login/register) and security, employs **Entity Framework Core** for seamless database CRUD interactions, and implements deep **Role-Based Access Control (RBAC)** mechanisms, making it an excellent case study for enterprise application development.

### 2. 💻 Technologies Used (Tech Stack)
The platform is developed using the absolute latest technologies from Microsoft and the broader modern web ecosystem:

*   **Backend Framework:** ASP.NET Core MVC (.NET 8.0)
*   **Programming Language:** C# 12
*   **Database:** Microsoft SQL Server
*   **ORM (Object-Relational Mapping):** Entity Framework Core 8.0
*   **Authentication & Security:** ASP.NET Core Identity (Encryption and robust authorization)
*   **Frontend Technologies:**
    *   HTML5 & CSS3
    *   JavaScript & jQuery
    *   Bootstrap 5 (For a highly responsive, mobile-first, and modern UI/UX)
    *   Toastr.js (For elegant user interactions and real-time toast notifications)
*   **Integrated Development Environment:** Visual Studio 2022

### 3. ✨ Key Features
*   🔑 **Secure User & Identity Management:** Flawless user registration, secure login, password management, and robust routing based on "Admin, Seller, Buyer" roles.
*   📦 **Advanced Seller Product Management:** Sellers can easily add, edit, and thoroughly manage product listings equipped with detailed images and stock tracking.
*   🛒 **Fluid Cart and Checkout Process:** Intuitive, clutter-free shopping cart functionality leading into simplified one-step order placement (checkout).
*   ⭐ **Favorites / Wishlist Module:** Users can interactively save items they like to their personal favorites list for quick access and future purchase.
*   🛡️ **Comprehensive Admin Dashboard:** A powerful centralized control panel granting full oversight for category management, user auditing, and total platform catalog moderation.
*   📱 **Fully Responsive Design:** A flawless user experience (UX) carefully optimized to look and work beautifully on all devices (mobile phone screens, tablets, ultra-wide desktop monitors).

### 4. 🖼️ Screenshots
*(You can add screenshots of the project interface in this section to showcase your work, e.g., `docs/screenshots/home.png`)*

### 5. 👨‍💻 Developers & Academic Info
*   **Developers:** Asilhan Boynukısa & Samet Arda Daştan
*   **Location:** TRNC / Famagusta (KKTC / Gazimağusa)
*   **Course:** BTBS420 - Enterprise Software Architectures (Kurumsal Yazılım Mimarileri)

&copy; 2024 - 2026 All Rights Reserved.
