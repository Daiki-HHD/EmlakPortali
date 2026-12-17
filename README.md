# Emlak Portalı

İnternet Programcılığı I dersi proje ödevi (öğrenci no. son rakamı **5** → *Emlak Portalı*).
ASP.NET Core MVC (.NET 8), Entity Framework Core (Code-First), SQL Server, Repository deseni, Bootstrap 4 (SB Admin 2).

## Özellikler

| İş paketi | Projede nerede |
|---|---|
| Veritabanı tasarımı, Code-First, Migration | `Models/`, `Migrations/`, başlangıç verisi `Models/SeedData.cs` |
| Model ve ViewModeller | `ViewModels/` (doğrulama mesajları Türkçe), `Mapping/MapProfile.cs` (AutoMapper) |
| Repository yapısı | `Repositories/` |
| Genel arayüz | Ana sayfa, ilan arama (filtre, sıralama, sayfalama), ilan detayı (galeri, harita, benzer ilanlar) |
| Kullanıcı sayfaları | İlanlarım, ilan ver / düzenle, favoriler, mesajlar, profil, parola değiştirme |
| Yönetim paneli | İlan onayı, kategoriler, iller (AJAX), kullanıcılar, roller |
| Fotoğraf yükleme | İlan başına en fazla 40 fotoğraf, tarayıcıda küçültme, kapak seçme, silme |
| ASP.NET Identity | `Program.cs` (`AddIdentity`), `Models/AppUser.cs`, `Models/AppRole.cs` |
| Rol (yetki) yönetimi | `RoleController`, Kullanıcılar > Düzenle |
| SignalR | `Hubs/GeneralHub.cs`: onay bekleyen ilan, yeni üye, anlık bağlantı sayısı, mesaj bildirimi |

### Rol ve iş kuralları
- **Admin**: her şeyi yönetir.
- **Moderator**: paneli görür, tüm ilanları görür ve onaylar; başkasının ilanını düzenleyemez.
- **Uye**: ilan verir, sadece kendi ilanlarını düzenler. Eklediği veya düzenlediği ilan onaya düşer.
- İlanı olan kategori, il veya üye silinemez. Son aktif yönetici silinemez.

### Güvenlik
- Parolalar Identity tarafından hash'lenir; 3 hatalı girişte hesap 3 dakika kilitlenir.
- Tüm POST isteklerinde CSRF doğrulaması var.
- Fotoğraf yüklemede sadece jpg/png/webp ve dosya başına en fazla 5 MB kabul edilir.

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
Add-Migration YeniMigration
Update-Database
```
veya komut satırı (proje klasöründe `dotnet tool restore` sonrası):
```
dotnet ef migrations add YeniMigration --project EmlakPortali
dotnet ef database update --project EmlakPortali
```
