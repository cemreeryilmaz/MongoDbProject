# Travelio

**Travel booking and tour management platform**

[English](README.en.md) · [Türkçe](README.md)

`C#` · `.NET 8` · `ASP.NET Core MVC` · `MongoDB` · `AutoMapper` · `FluentValidation` · `ClosedXML` · `QuestPDF` · `Chart.js`

Travelio brings tour management, date-based bookings, customer engagement and management reporting into a single MVC application. It focuses on MongoDB document modeling, aggregation and Turkish/English localization.

| 8 MongoDB collections | 2 languages | 2 report formats | 7 screenshots |
| :---: | :---: | :---: | :---: |

![Home page](screenshots/1.png)

## Contents

[Key features](#features) · [Technology stack](#stack) · [Architecture](#architecture) · [Database model](#database) · [MongoDB queries](#mongodb) · [Screenshots](#screenshots) · [Setup](#setup) · [Endpoints](#endpoints) · [Project structure](#structure) · [Code examples](#examples) · [Technical takeaways](#takeaways) · [Development notes](#notes)

<a id="features"></a>

## Key features

- **Tour management:** Multiple departure dates, date-specific capacity, daily itineraries, galleries and highlights.
- **Reservations:** Date selection, adult/child counts, automatic pricing and Pending / Confirmed / Cancelled statuses.
- **Reviews and ratings:** 1–5 star ratings and average rating calculation.
- **Favorites:** Add and remove saved tours.
- **Questions and answers:** Ask questions on tour details and receive administrator replies.
- **Profile:** Reservations, favorites, reviews and questions.
- **Multilingual content:** TR/EN with ASP.NET Core Localization and embedded LocalizedText.
- **Admin dashboard:** KPI cards, Chart.js, most-booked and highest-revenue tour reports.
- **Participant reporting:** Excel and PDF exports by tour and departure date.
- **Search and filtering:** Filter by destination, category, price range and rating.
- **Authentication:** Cookie authentication and Admin / customer role separation.

---

<a id="stack"></a>

## Technology stack

| Technology | Version | Description |
| --- | --- | --- |
| .NET | 8.0 | Application runtime |
| ASP.NET Core MVC | 8.0 | Web application framework |
| MongoDB.Driver | 3.10.0 | NoSQL database driver |
| AutoMapper | 12.0.1 | Object mapping |
| FluentValidation | 11.3.1 | Model validation |
| ClosedXML | 0.104.2 | Excel (.xlsx) reports |
| QuestPDF | 2024.12.3 | PDF reports |
| Chart.js | 4 | Dashboard charts |
| Bootstrap | 5.3 | Responsive UI |

---

<a id="architecture"></a>

## Architecture

Layers are organized in a single `Travel.Web` project. Controllers and Admin Areas use interface-based domain services. MongoDbContext centralizes MongoClient and collection access.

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

## Database model

`TravelDB` contains eight collections. Tour dates and itineraries are embedded, while tours, categories, destinations and users are also linked by document references. No migrations are required; seeding runs at startup.

| Collection | Contents |
| --- | --- |
| `Tours` | Multilingual title/description, Dates[], Itinerary[], Gallery[], Highlights[], Includes[], Excludes[]; category and destination references. |
| `Destinations` | City, country, image. |
| `Categories` | Multilingual tour categories. |
| `Reservations` | Guest counts, total price, status; Tour and User references. |
| `Users` | User information, roles, PBKDF2-SHA256 password hash. |
| `Comments` | Review, 1–5 rating; Tour and User references. |
| `Questions` | Question and admin answer; Tour and User references. |
| `Favorites` | Saved tour; Tour and User references. |

---

<a id="mongodb"></a>

## MongoDB queries

- **`Filter Builders`:** Search, category, price and rating filters.
- **`Aggregation Pipeline`:** Monthly reservation counts, most-booked and highest-revenue tours.
- **`$group / $sum`:** Statistical grouping and summation.
- **`Embedded Documents`:** Departure dates, capacity, itineraries and galleries.
- **`Atomic Updates`:** Single-document $inc for capacity adjustments.
- **`Regex Search`:** Case-insensitive search by title and country.

Note: Single-document `$inc` is atomic; the current capacity check and reservation insertion are not atomic together.

---

<a id="screenshots"></a>

## Screenshots

### 1. Home

![Home](screenshots/1.png)

### 2. Tour Listing and Filtering

![Tour Listing and Filtering](screenshots/2.png)

### 3. Tour Details and Booking

![Tour Details and Booking](screenshots/3.png)

### 4. User Profile

![User Profile](screenshots/4.png)

### 5. Admin Dashboard

![Admin Dashboard](screenshots/5.png)

### 6. Tour Management

![Tour Management](screenshots/6.png)

### 7. Reservation Management and Reporting

![Reservation Management and Reporting](screenshots/7.png)

---

<a id="setup"></a>

## Setup

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [MongoDB Community](https://www.mongodb.com/try/download/community) (`localhost:27017`) or MongoDB Atlas
- Visual Studio 2022 / VS Code

### 1. Clone the repository

```bash
git clone https://github.com/cemreeryilmaz/Travelio.git
cd Travelio
```

### 2. Configure the database connection

Configure `Travel.Web/appsettings.json` for your MongoDB instance. Do not commit Atlas credentials.

```json
{
  "DatabaseSettings": {
    "ConnectionString": "mongodb://localhost:27017",
    "DatabaseName": "TravelDB"
  }
}
```

### 3. Restore dependencies

```bash
dotnet restore
```

### 4. Run the application

Press F5 in Visual Studio or run:

```bash
dotnet run --project Travel.Web
```

Demo data (tours, users, etc.) is seeded at startup. Address: `http://localhost:5080`.

### Demo accounts

> Use only in an isolated local development environment. Do not deploy publicly with default passwords.

| Role | Email | Password |
| --- | --- | --- |
| Admin | `admin@travelio.com` | `Admin123` |
| Customer | `eylul@travelio.com` | `User123` |

---

<a id="endpoints"></a>

## Endpoints

### Public and user actions

Sign in for actions requiring authentication.

- `GET /` — Home: popular tours, destinations, reviews
- `GET /Tours` — Filtered tour list
- `GET /Tours/Detail/{id}` — Tour details
- `POST /Reservation/Create` — Create reservation
- `POST /Comment/Create` — Add review
- `POST /Question/Ask` — Ask question
- `POST /Favorite/Toggle` — Toggle favorite
- `GET /Profile` — Profile
- `GET /Home/SetLanguage?culture=en` — Change language

### Admin

- `GET /Admin/Dashboard` — KPIs and charts
- `GET /Admin/Tour` — Tour CRUD
- `GET /Admin/Reservation` — Reservation management
- `GET /Admin/Question` — Answer questions
- `GET /Admin/Report/Excel?tourId={id}` — Excel participant report
- `GET /Admin/Report/Pdf?tourId={id}` — PDF participant report

---

<a id="structure"></a>

## Project structure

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

## Code examples

### LocalizedText

Read embedded TR/EN content with fallback when the requested translation is empty.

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

### Most-booked tour — aggregation example

The original README’s `TourId`-based example is retained below. The current service groups by `TourTitle`.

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

## Technical takeaways

ASP.NET Core MVC and Areas, MongoDB and MongoDB.Driver, NoSQL document modeling and aggregation, service interfaces and DI, AutoMapper, FluentValidation, cookie authentication and role authorization, localization, ClosedXML/QuestPDF reports and Chart.js visualization.

---

<a id="notes"></a>

## Development notes

- Move capacity checks into the update filter and ensure consistency of booking/cancellation workflows.
- Restrict demo seeding to development.
- Review cancelled reservations and multilingual grouping keys in revenue reports.
- Improve indexes, pagination, automated testing and CI/CD.

These are proposed improvements, not completed features.

---

**Developer**: Cemre Eryılmaz · [GitHub](https://github.com/cemreeryilmaz) · [LinkedIn](https://www.linkedin.com/in/cemreeryilmaz/)
