#  Stok ve Sipariş Yönetim Sistemi  
#  Stock and Order Management System

---

## 🇹🇷 Türkçe

### Proje Hakkında
Bu proje, **Stok ve Sipariş Yönetim Sistemi** olarak geliştirilmiş web tabanlı bir uygulamadır.
Uygulama, **ASP.NET Core Web API** ve **ASP.NET Core MVC** kullanılarak
katmanlı mimari yapıda tasarlanmıştır.

Sistem; kullanıcı yetkilendirme, stok takibi, sipariş oluşturma ve sipariş onaylama
süreçlerini rol bazlı olarak yönetmektedir.

---

### Özellikler
- JWT tabanlı kullanıcı giriş sistemi
- Rol bazlı yetkilendirme (Admin / Personel)
- Stok ve ürün yönetimi
- Sipariş oluşturma ve listeleme
- Admin tarafından sipariş onaylama / reddetme
- Personel yönetimi (sadece Admin yetkisi)
- E-posta ile şifre sıfırlama
- Log (audit) mekanizması ile işlem takibi

---

### Kullanılan Teknolojiler
- ASP.NET Core Web API
- ASP.NET Core MVC
- Entity Framework Core (Code First)
- SQL Server
- JWT (JSON Web Token)
- Bootstrap
- Postman (API testleri)

---

### Uygulama Akışı
1. Sistemde dışarıdan kullanıcı kaydı (register) bulunmaz.
2. İlk Admin kullanıcı veritabanı üzerinden manuel olarak oluşturulur.
3. Admin, giriş yaptıktan sonra **Personel Yönetimi** ekranından personel ekler.
4. Personel kullanıcılar giriş ekranı üzerinden sisteme giriş yapar.
5. Personel, yalnızca kendi yetkileri dahilindeki işlemleri gerçekleştirir.
6. Admin, tüm siparişleri görüntüler ve onay / red işlemlerini yapar.

---

### Kullanıcı Rolleri

**Admin**
- Personel ekleme, silme ve güncelleme
- Ürün ve stok yönetimi
- Tüm siparişleri görüntüleme
- Sipariş onaylama / reddetme
- Yönetici paneli (dashboard) erişimi

**Personel**
- Stok listesini görüntüleme
- Sipariş oluşturma
- Kendi siparişlerini görüntüleme

---

### Veritabanı Yapısı
Sistemde kullanılan temel tablolar:
- Users
- Roles
- Items
- Stocks
- Orders
- OrderDetails
- LogEntries

Veritabanı, **Entity Framework Core – Code First** yaklaşımı ile tasarlanmıştır.

---

### Notlar
- Veritabanı içerikleri güvenlik nedeniyle GitHub deposuna dahil edilmemiştir.
- Kullanıcı oluşturma işlemleri güvenlik amacıyla sadece Admin yetkisine açıktır.

---

## 🇬🇧 English

### About the Project
This project is a **Stock and Order Management System** developed as a web-based application.
It is built using **ASP.NET Core Web API** and **ASP.NET Core MVC**
with a layered architecture.

The system manages authorization, stock tracking, order creation,
and order approval processes in a role-based manner.

---

### Features
- JWT-based authentication system
- Role-based authorization (Admin / Personnel)
- Stock and product management
- Order creation and listing
- Order approval / rejection by Admin
- Personnel management (Admin only)
- Email-based password reset
- Audit logging mechanism for tracking operations

---

### Technologies Used
- ASP.NET Core Web API
- ASP.NET Core MVC
- Entity Framework Core (Code First)
- SQL Server
- JWT (JSON Web Token)
- Bootstrap
- Postman (API Testing)

---

### Application Flow
1. The system does not provide public user registration.
2. The initial Admin user is created manually in the database.
3. After logging in, the Admin can create personnel users via the Personnel Management section.
4. Personnel users log in through the login screen.
5. Personnel users can perform only the actions allowed by their role.
6. The Admin can view and approve or reject all orders.

---

### Database Design
Main tables used in the system:
- Users
- Roles
- Items
- Stocks
- Orders
- OrderDetails
- LogEntries

The database is designed using the **Entity Framework Core – Code First** approach.

---

### Notes
- Database contents are not included in the GitHub repository for security reasons.
- User creation is restricted to Admin users to ensure system security.
