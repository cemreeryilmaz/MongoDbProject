# ✈️ Travelio - Tur Rezervasyon Platformu

Modern bir **ASP.NET Core 8.0 MVC** uygulaması ile inşa edilmiş, tam işlevli bir **tur rezervasyon ve yönetim platformu**. **MongoDB** (NoSQL) veritabanı, AutoMapper, FluentValidation, Chart.js, ClosedXML ve QuestPDF entegrasyonları ile geliştirilmiştir. Türkçe / İngilizce çok dilli destek içerir.

---

## 📋 Proje Özellikleri

### 🎯 Ana Özellikler

- **🧳 Tur Yönetimi** - Çok tarihli turlar, tarih bazlı kontenjan, gün gün program (itinerary), galeri ve öne çıkan özellikler
- **📅 Rezervasyon Sistemi** - Tarih seçimi, yetişkin/çocuk sayısı, otomatik toplam fiyat ve durum yönetimi (Bekliyor / Onaylandı / İptal)
- **⭐ Yorum & Puanlama** - 1-5 yıldız değerlendirme, ortalama puan hesaplama
- **❤️ Favoriler** - Turları favorilere ekleme/çıkarma
- **❓ Soru-Cevap** - Kullanıcılar tur detayından soru sorar, admin yanıtlar
- **👤 Profil Alanı** - Kullanıcının rezervasyonları, favorileri, yorumları ve soruları
- **🌐 Çok Dilli İçerik** - Türkçe & İngilizce (ASP.NET Core Localization + gömülü `LocalizedText`)
- **📊 Admin Dashboard** - KPI kartları, Chart.js grafikleri, MongoDB Aggregation ile en çok rezervasyon / en yüksek gelir raporları
- **📈 Katılımcı Raporu** - Tur ve tarihe göre Excel (ClosedXML) ve PDF (QuestPDF) çıktısı
- **🔎 Arama & Filtreleme** - Destinasyon, kategori, fiyat aralığı ve puana göre filtreleme
- **🔐 Kimlik Doğrulama** - Cookie tabanlı authentication, rol bazlı yetkilendirme (Admin / User)

### 🔧 Teknoloji Stack

| Teknoloji | Versiyon | Açıklama |
|-----------|----------|----------|
| **.NET** | 8.0 | Microsoft .NET framework |
| **ASP.NET Core MVC** | 8.0 | Web uygulama çatısı |
| **MongoDB.Driver** | 3.10.0 | NoSQL veritabanı sürücüsü |
| **AutoMapper** | 12.0.1 | Nesne eşleme (object mapping) |
| **FluentValidation** | 11.3.1 | Model doğrulama kuralları |
| **ClosedXML** | 0.104.2 | Excel (.xlsx) rapor üretimi |
| **QuestPDF** | 2024.12.3 | PDF rapor üretimi |
| **Chart.js** | 4 | Dashboard grafikleri |
| **Bootstrap** | 5.3 | Responsive UI framework |

---

## 🗄️ Veritabanı Şeması

Bu proje **MongoDB** kullanır; ilişkiler yerine gömülü (embedded) dokümanlardan yararlanır. Uygulama ilk açıldığında örnek veriler otomatik olarak seed edilir (migration gerekmez).

```
📊 Veritabanı: TravelDB (MongoDB)

├── Tours
│   ├── Tur bilgileri (çok dilli başlık/açıklama)
│   ├── Dates[]      → tarih + kontenjan (embedded)
│   ├── Itinerary[]  → gün gün program (embedded)
│   ├── Gallery[], Highlights[], Includes[], Excludes[]
│   └── → Ref: Category, Destination
│
├── Destinations
│   └── Şehir / ülke ve görsel
│
├── Categories
│   └── Tur kategorileri (çok dilli)
│
├── Reservations
│   ├── Rezervasyon bilgileri, katılımcı sayısı, toplam ücret
│   ├── Durum (Bekliyor, Onaylandı, İptal)
│   └── → Ref: Tour, User
│
├── Users
│   ├── Kullanıcı bilgileri, rol (Admin / User)
│   └── Hash'lenmiş şifre (PBKDF2 + SHA256)
│
├── Comments
│   └── Yorum + puan (1-5) → Ref: Tour, User
│
├── Questions
│   ├── Soru ve admin yanıtı
│   └── → Ref: Tour, User
│
└── Favorites
    └── Kullanıcının favori turları → Ref: Tour, User
```

---

## 🚀 Başlangıç

### Gereksinimler

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download)
- [MongoDB](https://www.mongodb.com/try/download/community) (yerelde `localhost:27017`) veya MongoDB Atlas
- Visual Studio 2022 / VS Code

### Kurulum Adımları

#### 1. Depoyu Klonlayın

```bash
git clone https://github.com/KULLANICI_ADIN/Travelio.git
cd Travelio
```

#### 2. Veritabanı Bağlantısını Yapılandırın

`Travel.Web/appsettings.json` dosyasındaki bağlantı dizesini kendi MongoDB örneğinize göre güncelleyin:

```json
{
  "DatabaseSettings": {
    "ConnectionString": "mongodb://localhost:27017",
    "DatabaseName": "TravelDB"
  }
}
```

#### 3. Bağımlılıkları Yükleyin

```bash
dotnet restore
```

#### 4. Uygulamayı Çalıştırın

Visual Studio'da **F5** tuşuna basın veya terminalde:

```bash
dotnet run --project Travel.Web
```

Uygulama açıldığında örnek veriler (turlar, kullanıcılar vb.) otomatik olarak eklenir. Uygulama şu adreste çalışır: `http://localhost:5080`

### 🔑 Demo Hesaplar

| Rol | E-posta | Şifre |
|-----|---------|-------|
| **Yönetici** | `admin@travelio.com` | `Admin123` |
| **Kullanıcı** | `eylul@travelio.com` | `User123` |

---

## 📁 Proje Yapısı

```
MongoDbProject/
└── Travel.Web/
    ├── Context/
    │   └── MongoDbContext.cs            # MongoDB koleksiyon erişimi
    │
    ├── Controllers/                     # Public (kullanıcı) tarafı
    │   ├── HomeController.cs            # Ana sayfa + dil değiştirme
    │   ├── ToursController.cs          # Tur listesi & detay
    │   ├── AccountController.cs        # Kayıt / giriş / çıkış
    │   ├── ProfileController.cs        # Profil alanı
    │   ├── ReservationController.cs    # Rezervasyon oluşturma
    │   ├── CommentController.cs        # Yorum ekleme/silme
    │   ├── QuestionController.cs       # Soru sorma
    │   └── FavoriteController.cs       # Favori ekle/çıkar
    │
    ├── Areas/Admin/                     # Yönetim paneli
    │   ├── Controllers/
    │   │   ├── DashboardController.cs   # KPI & grafikler
    │   │   ├── TourController.cs        # Tur CRUD
    │   │   ├── ReservationController.cs # Rezervasyon yönetimi
    │   │   ├── QuestionController.cs    # Soru yanıtlama
    │   │   ├── CategoryController.cs    # Kategori yönetimi
    │   │   ├── DestinationController.cs # Destinasyon yönetimi
    │   │   └── ReportController.cs      # Excel / PDF rapor
    │   └── Views/
    │
    ├── Entities/
    │   ├── Tour.cs, Reservation.cs, Category.cs, Destination.cs
    │   ├── User.cs, Comment.cs, Question.cs, Favorite.cs
    │   ├── Enums.cs                     # ReservationStatus, TourStatus, UserRole
    │   └── Common/LocalizedText.cs      # Çok dilli metin (TR/EN)
    │
    ├── DTOs/                            # Veri transfer nesneleri
    ├── Services/                        # İş katmanı (I* arayüzleri + implementasyon)
    │   ├── TourServices/  ReservationServices/  CommentServices/
    │   ├── QuestionServices/  FavoriteServices/  ReportServices/
    │   ├── CategoryServices/  DestinationServices/  UserServices/
    │   ├── SeedServices/                # Başlangıç örnek verisi
    │   └── Localization/                # TR/EN arayüz çevirici
    │
    ├── Validations/                     # FluentValidation kuralları
    ├── Helpers/
    │   ├── ClaimsHelper.cs              # Kimlik/claim yardımcıları
    │   ├── CultureHelper.cs             # Geçerli dil
    │   └── PasswordHasher.cs            # PBKDF2 şifre hash'leme
    │
    ├── Models/ViewModels.cs             # Sayfa ViewModel'leri
    ├── Settings/                        # DatabaseSettings
    ├── Views/                           # Razor sayfaları
    ├── wwwroot/                         # css / js / statik dosyalar
    ├── appsettings.json
    ├── Program.cs                       # Uygulama giriş noktası & DI
    └── Travel.Web.csproj
```

---

## 🎥 Ekran Görüntüleri

> Aşağıdaki görselleri repoya `screenshots/` klasörü açıp eklediğinizde otomatik görünür.

### 1. Ana Sayfa
![Ana Sayfa](screenshots/1.png)

### 2. Tur Listeleme & Filtreleme
![Tur Listeleme](screenshots/2.png)

### 3. Tur Detay & Rezervasyon
![Tur Detay](screenshots/3.png)

### 4. Profil Alanı
![Profil](screenshots/4.png)

### 5. Admin Dashboard
![Dashboard](screenshots/5.png)

### 6. Tur Yönetimi
![Tur Yönetimi](screenshots/6.png)

### 7. Rezervasyon Yönetimi & Rapor
![Rezervasyonlar](screenshots/7.png)

---

## 🧩 MongoDB Sorgu & Aggregation Örnekleri

Proje kapsamında MongoDB Driver ile kullanılan başlıca teknikler:

- **Filter Builders** - Arama, kategori, fiyat ve puan bazlı filtreleme
- **Aggregation Pipeline** - Aylık rezervasyon sayıları, en çok rezervasyon yapılan tur, en yüksek gelirli tur
- **$group & $sum** - İstatistiksel gruplama ve toplama
- **Embedded Documents** - Tur tarihleri, itinerary ve galeri gömülü dokümanları
- **Atomic Updates** - Rezervasyonda kontenjan artırma/azaltma
- **Regex Search** - Başlık ve ülke üzerinde büyük/küçük harf duyarsız arama

---

## 🛠️ Başlıca Endpoint'ler

### Public
- `GET  /` - Ana sayfa (popüler turlar, destinasyonlar, yorumlar)
- `GET  /Tours` - Tur listesi (filtreli)
- `GET  /Tours/Detail/{id}` - Tur detayı
- `POST /Reservation/Create` - Rezervasyon oluştur
- `POST /Comment/Create` - Yorum ekle
- `POST /Question/Ask` - Soru sor
- `POST /Favorite/Toggle` - Favori ekle/çıkar
- `GET  /Profile` - Profil alanı
- `GET  /Home/SetLanguage?culture=en` - Dil değiştir

### Admin
- `GET  /Admin/Dashboard` - Dashboard & KPI
- `GET  /Admin/Tour` - Tur yönetimi (CRUD)
- `GET  /Admin/Reservation` - Rezervasyon yönetimi
- `GET  /Admin/Question` - Soru yanıtlama
- `GET  /Admin/Report/Excel?tourId={id}` - Excel katılımcı raporu
- `GET  /Admin/Report/Pdf?tourId={id}` - PDF katılımcı raporu

---

## 📝 Kod Örnekleri

### Çok Dilli İçerik (LocalizedText)

```csharp
public class LocalizedText
{
    public string Tr { get; set; } = string.Empty;
    public string En { get; set; } = string.Empty;

    public string Get(string culture)
    {
        var lang = (culture ?? "tr").Split('-')[0].ToLowerInvariant();
        return lang == "en" ? (string.IsNullOrWhiteSpace(En) ? Tr : En)
                            : (string.IsNullOrWhiteSpace(Tr) ? En : Tr);
    }
}
```

### MongoDB Aggregation - En Çok Rezervasyon Yapılan Tur

```csharp
var pipeline = new[]
{
    new BsonDocument("$group", new BsonDocument
    {
        { "_id", "$TourId" },
        { "count", new BsonDocument("$sum", 1) }
    }),
    new BsonDocument("$sort", new BsonDocument("count", -1)),
    new BsonDocument("$limit", 1)
};
```

---

## 🎓 Öğrenme Kaynakları

Bu proje aşağıdaki konuları öğrenmek için harika bir kaynaktır:

- ✅ ASP.NET Core 8.0 MVC mimarisi ve Areas kullanımı
- ✅ MongoDB & MongoDB.Driver - NoSQL veri modelleme ve embedded dokümanlar
- ✅ MongoDB Aggregation Pipeline ile raporlama
- ✅ Service/Repository katman ayrımı ve Dependency Injection
- ✅ AutoMapper ile nesne eşleme
- ✅ FluentValidation ile model doğrulama
- ✅ Cookie tabanlı kimlik doğrulama ve rol bazlı yetkilendirme
- ✅ ASP.NET Core Localization ile çok dilli uygulama
- ✅ ClosedXML & QuestPDF ile Excel/PDF çıktısı üretme
- ✅ Chart.js ile veri görselleştirme

---

<div align="center">

**⭐ Bu projeyi yararlı bulduysanız, lütfen star vermeyi unutmayın! ⭐**

Made with ❤️ using ASP.NET Core & MongoDB

</div>
