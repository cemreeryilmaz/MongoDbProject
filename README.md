# Travelio

**Tur rezervasyonu ve turizm operasyon yönetimi platformu**

[Türkçe](README.md) · [English](README.en.md)

`C#` · `.NET 8` · `ASP.NET Core MVC` · `MongoDB` · `AutoMapper` · `FluentValidation` · `ClosedXML` · `QuestPDF` · `Chart.js`

Travelio, tur yönetimi, tarih bazlı rezervasyon, müşteri etkileşimi ve yönetim raporlarını tek bir MVC uygulamasında bir araya getirir. MongoDB doküman modelleme, aggregation ve Türkçe/İngilizce yerelleştirme üzerine odaklanır.

| 8 MongoDB koleksiyonu | 2 dil | 2 rapor formatı | 7 ekran görüntüsü |
| :---: | :---: | :---: | :---: |

![Ana sayfa](screenshots/1.png)

## İçindekiler

[Temel özellikler](#features) · [Teknolojiler](#stack) · [Mimari](#architecture) · [Veritabanı modeli](#database) · [MongoDB sorguları](#mongodb) · [Ekran görüntüleri](#screenshots) · [Kurulum](#setup) · [Uç noktalar](#endpoints) · [Proje yapısı](#structure) · [Kod örnekleri](#examples) · [Teknik kazanımlar](#takeaways) · [Geliştirme notları](#notes)

<a id="features"></a>

## Temel özellikler

- **Tur yönetimi:** Çok tarihli turlar, tarih bazlı kontenjan, gün gün program, galeri ve öne çıkan özellikler.
- **Rezervasyon:** Tarih seçimi, yetişkin/çocuk sayısı, otomatik fiyat hesaplama ve Bekliyor / Onaylandı / İptal durumları.
- **Yorum ve puanlama:** 1–5 yıldız ve ortalama puan hesaplama.
- **Favoriler:** Tur ekleme ve çıkarma.
- **Soru-cevap:** Tur detayından soru sorma ve yönetici yanıtı.
- **Profil:** Rezervasyonlar, favoriler, yorumlar ve sorular.
- **Çok dilli içerik:** ASP.NET Core Localization ve gömülü LocalizedText ile TR/EN.
- **Yönetim paneli:** KPI kartları, Chart.js, en çok rezervasyon ve en yüksek gelir raporları.
- **Katılımcı raporu:** Tur ve tarihe göre Excel ve PDF çıktıları.
- **Arama ve filtreleme:** Destinasyon, kategori, fiyat aralığı ve puana göre filtreler.
- **Kimlik doğrulama:** Cookie tabanlı authentication ve Admin / müşteri rol ayrımı.

---

<a id="stack"></a>

## Teknolojiler

| Teknoloji | Versiyon | Açıklama |
| --- | --- | --- |
| .NET | 8.0 | Uygulama çalışma ortamı |
| ASP.NET Core MVC | 8.0 | Web uygulama çatısı |
| MongoDB.Driver | 3.10.0 | NoSQL veritabanı sürücüsü |
| AutoMapper | 12.0.1 | Nesne eşleme |
| FluentValidation | 11.3.1 | Model doğrulama |
| ClosedXML | 0.104.2 | Excel (.xlsx) raporları |
| QuestPDF | 2024.12.3 | PDF raporları |
| Chart.js | 4 | Dashboard grafikleri |
| Bootstrap | 5.3 | Responsive arayüz |

---

<a id="architecture"></a>

## Mimari

Katmanlar tek `Travel.Web` projesinde düzenlenmiştir. Controller ve Admin Areas, arayüzlerle tanımlanmış domain servislerini kullanır. MongoDbContext, MongoClient ve koleksiyon erişimini merkezileştirir.

```mermaid
flowchart TD
    A[Public MVC / Admin Areas] --> B[Domain Services]
    B --> C[MongoDbContext]
    C --> D[(MongoDB - TravelDB)]
    B --> E[Excel / PDF Reports]
    F[DI / Validation / Localization / Cookie Auth] -.-> A
    F -.-> B
```

---

<a id="database"></a>

## Veritabanı modeli

`TravelDB` sekiz koleksiyon içerir. Tur tarihleri ve programı gibi bilgiler gömülüdür; tur, kategori, destinasyon ve kullanıcılar arasında doküman referansları da bulunur. Migration gerekmez; açılışta seed işlemi çalışır.

| Koleksiyon | İçerik |
| --- | --- |
| `Tours` | Çok dilli başlık/açıklama, Dates[], Itinerary[], Gallery[], Highlights[], Includes[], Excludes[]; kategori ve destinasyon referansları. |
| `Destinations` | Şehir, ülke, görsel. |
| `Categories` | Çok dilli tur kategorileri. |
| `Reservations` | Katılımcı sayısı, toplam fiyat, durum; Tour ve User referansları. |
| `Users` | Kullanıcı bilgileri, roller, PBKDF2-SHA256 parola özeti. |
| `Comments` | Yorum, 1–5 puan; Tour ve User referansları. |
| `Questions` | Soru ve yönetici yanıtı; Tour ve User referansları. |
| `Favorites` | Favori tur; Tour ve User referansları. |

---

<a id="mongodb"></a>

## MongoDB sorguları

- **`Filter Builders`:** Arama, kategori, fiyat ve puan filtreleri.
- **`Aggregation Pipeline`:** Aylık rezervasyon sayısı, en çok rezervasyon ve en yüksek gelirli tur.
- **`$group / $sum`:** İstatistiksel gruplama ve toplama.
- **`Embedded Documents`:** Tarih, kontenjan, program ve galeri bilgileri.
- **`Atomic Updates`:** Kontenjan artırma/azaltmada tek doküman üzerinde $inc.
- **`Regex Search`:** Başlık ve ülke üzerinde büyük/küçük harf duyarsız arama.

Not: Tek dokümandaki `$inc` atomiktir; mevcut kontenjan kontrolü ve rezervasyon kaydı birlikte atomik değildir.

---

<a id="screenshots"></a>

## Ekran görüntüleri

### 1. Ana Sayfa

![Ana Sayfa](screenshots/1.png)

### 2. Tur Listeleme ve Filtreleme

![Tur Listeleme ve Filtreleme](screenshots/2.png)

### 3. Tur Detayı ve Rezervasyon

![Tur Detayı ve Rezervasyon](screenshots/3.png)

### 4. Profil Alanı

![Profil Alanı](screenshots/4.png)

### 5. Admin Dashboard

![Admin Dashboard](screenshots/5.png)

### 6. Tur Yönetimi

![Tur Yönetimi](screenshots/6.png)

### 7. Rezervasyon Yönetimi ve Rapor

![Rezervasyon Yönetimi ve Rapor](screenshots/7.png)

---

<a id="setup"></a>

## Kurulum

### Gereksinimler

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [MongoDB Community](https://www.mongodb.com/try/download/community) (`localhost:27017`) veya MongoDB Atlas
- Visual Studio 2022 / VS Code

### 1. Depoyu klonlayın

```bash
git clone https://github.com/cemreeryilmaz/Travelio.git
cd Travelio
```

### 2. Veritabanı bağlantısını yapılandırın

`Travel.Web/appsettings.json` dosyasını kendi MongoDB örneğinize göre düzenleyin. Atlas kimlik bilgilerini GitHub’a yüklemeyin.

```json
{
  "DatabaseSettings": {
    "ConnectionString": "mongodb://localhost:27017",
    "DatabaseName": "TravelDB"
  }
}
```

### 3. Bağımlılıkları yükleyin

```bash
dotnet restore
```

### 4. Uygulamayı çalıştırın

Visual Studio’da F5 veya terminalde:

```bash
dotnet run --project Travel.Web
```

Örnek veriler (turlar, kullanıcılar vb.) başlangıçta otomatik eklenir. Adres: `http://localhost:5080`.

### Demo hesapları

> Yalnızca yerel, izole geliştirme ortamında kullanın. Varsayılan parolalarla internete açık kurulum yapmayın.

| Rol | E-posta | Parola |
| --- | --- | --- |
| Admin | `admin@travelio.com` | `Admin123` |
| Müşteri | `eylul@travelio.com` | `User123` |

---

<a id="endpoints"></a>

## Uç noktalar

### Kullanıcı ve public işlemler

Oturum gerektiren işlemler için giriş yapılmalıdır.

- `GET /` — Ana sayfa: popüler turlar, destinasyonlar, yorumlar
- `GET /Tours` — Filtreli tur listesi
- `GET /Tours/Detail/{id}` — Tur detayı
- `POST /Reservation/Create` — Rezervasyon oluştur
- `POST /Comment/Create` — Yorum ekle
- `POST /Question/Ask` — Soru sor
- `POST /Favorite/Toggle` — Favori ekle/çıkar
- `GET /Profile` — Profil
- `GET /Home/SetLanguage?culture=en` — Dil değiştir

### Admin

- `GET /Admin/Dashboard` — KPI ve grafikler
- `GET /Admin/Tour` — Tur CRUD
- `GET /Admin/Reservation` — Rezervasyon yönetimi
- `GET /Admin/Question` — Soru yanıtlama
- `GET /Admin/Report/Excel?tourId={id}` — Excel katılımcı raporu
- `GET /Admin/Report/Pdf?tourId={id}` — PDF katılımcı raporu

---

<a id="structure"></a>

## Proje yapısı

```text
Travelio/
├── Travel.Web/
│   ├── Context/MongoDbContext.cs
│   ├── Controllers/
│   │   ├── HomeController.cs
│   │   ├── ToursController.cs
│   │   ├── AccountController.cs
│   │   ├── ProfileController.cs
│   │   ├── ReservationController.cs
│   │   ├── CommentController.cs
│   │   ├── QuestionController.cs
│   │   └── FavoriteController.cs
│   ├── Areas/Admin/
│   │   ├── Controllers/
│   │   │   ├── DashboardController.cs
│   │   │   ├── TourController.cs
│   │   │   ├── ReservationController.cs
│   │   │   ├── QuestionController.cs
│   │   │   ├── CategoryController.cs
│   │   │   ├── DestinationController.cs
│   │   │   └── ReportController.cs
│   │   └── Views/
│   ├── Entities/
│   │   ├── Tour.cs, Reservation.cs, Category.cs, Destination.cs
│   │   ├── User.cs, Comment.cs, Question.cs, Favorite.cs
│   │   ├── Enums.cs
│   │   └── Common/LocalizedText.cs
│   ├── DTOs/
│   ├── Services/
│   │   ├── TourServices/ ReservationServices/ CommentServices/
│   │   ├── QuestionServices/ FavoriteServices/ ReportServices/
│   │   ├── CategoryServices/ DestinationServices/ UserServices/
│   │   ├── BannerServices/ RouteServices/ SeedServices/
│   │   └── Localization/
│   ├── Validations/
│   ├── Helpers/
│   │   ├── ClaimsHelper.cs
│   │   ├── CultureHelper.cs
│   │   └── PasswordHasher.cs
│   ├── Models/ViewModels.cs
│   ├── Settings/
│   ├── Views/
│   ├── wwwroot/
│   ├── appsettings.json
│   ├── Program.cs
│   └── Travel.Web.csproj
├── screenshots/
├── README.md
└── README.en.md
```

---

<a id="examples"></a>

## Kod örnekleri

### LocalizedText

Gömülü TR/EN metinleri, diğer dil boşsa mevcut metne dönerek okuma.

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

### En çok rezervasyon alan tur — Aggregation örneği

Mevcut README’deki `TourId` tabanlı örnek aşağıda korunmuştur. Uygulamadaki güncel servis ise `TourTitle` üzerinden gruplar.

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

<a id="takeaways"></a>

## Teknik kazanımlar

ASP.NET Core MVC ve Areas, MongoDB ve MongoDB.Driver, NoSQL doküman modelleme ve aggregation, servis arayüzleri ve DI, AutoMapper, FluentValidation, cookie authentication ve rol yetkilendirme, Localization, ClosedXML/QuestPDF raporları ve Chart.js veri görselleştirme.

---

<a id="notes"></a>

## Geliştirme notları

- Kontenjan kontrolünün güncelleme filtresine taşınması ve rezervasyon/iptal işlemlerinin tutarlılığının sağlanması.
- Demo seed işleminin geliştirme ortamıyla sınırlandırılması.
- Gelir raporlarında iptal durumlarının ve çok dilli gruplama anahtarlarının değerlendirilmesi.
- İndeksler, sayfalama, otomatik testler ve CI/CD iyileştirmeleri.

Bu maddeler planlanan iyileştirmelerdir; tamamlanmış özellikler değildir.

---

**Geliştirici**: Cemre Eryılmaz · [GitHub](https://github.com/cemreeryilmaz) · [LinkedIn](https://www.linkedin.com/in/cemreeryilmaz/)
