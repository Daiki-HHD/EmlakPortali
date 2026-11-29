# Emlak Portalı

İnternet Programcılığı I dersi proje ödevi (öğrenci no. son rakamı **5** → *Emlak Portalı*).
ASP.NET Core MVC (.NET 8), Entity Framework Core (Code-First), SQL Server, Repository deseni, Bootstrap 4 (SB Admin 2).

## Özellikler (Ara Sınav)

| İş paketi | Projede nerede |
|---|---|
| Veritabanının tasarımı | `Models/` → `Listing`, `Category`, `City`, `User` (+ `BaseEntity`) |
| Model ve ViewModeller | `Models/`, `ViewModels/` (doğrulama mesajları Türkçe), `Mapping/MapProfile.cs` (AutoMapper) |
| Veritabanı bağlantısı ve Migration | `appsettings.json` → `sqlCon`, `Migrations/`, başlangıç verisi `Models/SeedData.cs` |
| Repository yapısı | `Repositories/GenericRepository.cs` + her tablo için repository |
| Yönetim paneli tasarımı | `Views/Shared/_LayoutAdmin.cshtml` (SB Admin 2, Bootstrap 4), istatistik kartlı ana sayfa |
| Cookie bazlı oturum ve yetkilendirme | `Program.cs` (AddCookie), `HomeController` Login/Register/Logout, `[Authorize(Roles = "Admin")]` |
| Yönetici sayfaları | İlanlar, Kategoriler, İller, Kullanıcılar (ekle / düzenle / sil) |
| AJAX kullanımı | **İller** sayfası tamamen AJAX (listele/ekle/düzenle/sil), **İlanlar** listesinde tek tıkla yayına al/kaldır |

### Rol ve iş kuralları
- **Admin**: tüm ilanları, kategorileri, illeri ve kullanıcıları yönetir; ilanları onaylar (yayına alır).
- **Uye**: kayıt olur, ilan verir, sadece **kendi** ilanlarını görür/düzenler/siler. Üyenin eklediği veya düzenlediği ilan **yönetici onayına** düşer.
- İlanı olan kategori, il veya üye silinemez (pasif yapılabilir). Son aktif yönetici silinemez / üyeliğe düşürülemez.
- Pasif yapılan üye oturum açamaz; açık oturumu varsa bir sonraki istekte kapanır (silinen veya rolü değişen kullanıcı için de aynı).

### Güvenlik
- Parolalar `PasswordHasher` (PBKDF2) ile hash'lenerek saklanır.
- Tüm POST isteklerinde CSRF (antiforgery) doğrulaması var; AJAX istekleri token'ı header ile gönderir.
- Fotoğraf yüklemede sadece jpg/png/webp ve en fazla 5 MB kabul edilir.

## Çalıştırma

1. Visual Studio 2022 ile `EmlakPortali.sln` dosyasını açın ve **F5** ile çalıştırın.
2. Uygulama ilk açılışta veritabanını **otomatik oluşturur** (migration'ları uygular) ve yönetici hesabını ekler.

Varsayılan yönetici: kullanıcı adı **admin**, parola **Admin123**. Bu hesap sadece veritabanı boşken eklenir ve yerel demo içindir; proje gerçek bir sunucuya yüklenecekse ilk çalıştırmadan önce `Models/SeedData.cs` içindeki parola değiştirilmelidir.

### Bağlantı cümlesi
Varsayılan olarak SQL Server **LocalDB** kullanılır. Laboratuvardaki SQL Server için `appsettings.json` içindeki `sqlCon` değerini değiştirin, örneğin:

```
Data Source=.;Initial Catalog=EmlakPortaliDB;User Id=sa;Password=PAROLA;TrustServerCertificate=True
```

### Migration komutları
Package Manager Console:
```
Add-Migration m2
Update-Database
```
veya komut satırı (proje klasöründe `dotnet tool restore` sonrası):
```
dotnet ef migrations add m2 --project EmlakPortali
dotnet ef database update --project EmlakPortali
```

## Final için yapılacaklar
- Kullanıcı arayüzü: ana sayfa, ilan arama/filtreleme (il, kategori, satılık/kiralık, fiyat aralığı), ilan detay sayfası
- Kullanıcı sayfaları: ilan sahibine mesaj gönderme, favori ilanlar, profil
- Yönetici panelinde SignalR (yeni ilan / mesaj geldiğinde anlık bildirim)
- ASP.NET Identity üyelik sistemine geçiş ve rol yönetimi sayfası
- GitHub güncellemesi ve YouTube tanıtım videosu
