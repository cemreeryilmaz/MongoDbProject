using MongoDB.Driver;
using Travel.Web.Context;
using Travel.Web.Entities;
using Travel.Web.Entities.Common;
using Travel.Web.Helpers;

namespace Travel.Web.Services.SeedServices
{
    public class SeedService : ISeedService
    {
        private readonly MongoDbContext _context;

        public SeedService(MongoDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            await SeedUsersAsync();
            var categories = await SeedCategoriesAsync();
            await SeedDestinationsAsync();
            await SeedToursAsync(categories);
            await SeedInteractionsAsync();
        }

        private async Task SeedUsersAsync()
        {
            if (await _context.Users.Find(_ => true).AnyAsync()) return;

            await _context.Users.InsertManyAsync(new[]
            {
                new User
                {
                    FirstName = "Murat", LastName = "Yücedağ",
                    Email = "admin@travelio.com", Phone = "+90 555 000 00 00",
                    PasswordHash = PasswordHasher.Hash("Admin123"),
                    Role = UserRole.Admin, City = "İstanbul"
                },
                new User
                {
                    FirstName = "Eylül", LastName = "Yılmaz",
                    Email = "eylul@travelio.com", Phone = "+90 532 123 45 67",
                    PasswordHash = PasswordHasher.Hash("User123"),
                    Role = UserRole.Customer, City = "İstanbul"
                }
            });
        }

        private async Task<Dictionary<string, Category>> SeedCategoriesAsync()
        {
            var existing = await _context.Categories.Find(_ => true).ToListAsync();
            if (existing.Count > 0)
                return existing.ToDictionary(c => c.Name.Tr, c => c);

            var categories = new List<Category>
            {
                new() { Name = new LocalizedText("Kültür Turu", "Culture Tour"), Slug = "kultur" },
                new() { Name = new LocalizedText("Şehir Turu", "City Tour"), Slug = "sehir" },
                new() { Name = new LocalizedText("Doğa & Macera", "Nature & Adventure"), Slug = "doga" },
                new() { Name = new LocalizedText("Romantik Rota", "Romantic Route"), Slug = "romantik" },
                new() { Name = new LocalizedText("Gastronomi", "Gastronomy"), Slug = "gastronomi" },
                new() { Name = new LocalizedText("Kış & Kuzey Işıkları", "Winter & Northern Lights"), Slug = "kis" },
                new() { Name = new LocalizedText("Uzak Doğu", "Far East"), Slug = "uzakdogu" }
            };
            await _context.Categories.InsertManyAsync(categories);
            return categories.ToDictionary(c => c.Name.Tr, c => c);
        }

        private async Task SeedDestinationsAsync()
        {
            if (await _context.Destinations.Find(_ => true).AnyAsync()) return;

            await _context.Destinations.InsertManyAsync(new[]
            {
                new Destination { Country = "Fransa", City = "Paris", Title = new LocalizedText("Paris", "Paris"), ImageUrl = "https://images.unsplash.com/photo-1522093007474-d86e9bf7ba6f?auto=format&fit=crop&w=1200&q=80" },
                new Destination { Country = "İtalya", City = "Roma", Title = new LocalizedText("Roma", "Rome"), ImageUrl = "https://images.unsplash.com/photo-1552832230-c0197dd311b5?auto=format&fit=crop&w=1200&q=80" },
                new Destination { Country = "Hollanda", City = "Amsterdam", Title = new LocalizedText("Amsterdam", "Amsterdam"), ImageUrl = "https://images.unsplash.com/photo-1534351590666-13e3e96b5017?auto=format&fit=crop&w=1200&q=80" },
                new Destination { Country = "Japonya", City = "Tokyo", Title = new LocalizedText("Tokyo", "Tokyo"), ImageUrl = "https://images.unsplash.com/photo-1540959733332-eab4deabeeaf?auto=format&fit=crop&w=1200&q=80" },
                new Destination { Country = "İspanya", City = "Barselona", Title = new LocalizedText("Barselona", "Barcelona"), ImageUrl = "https://images.unsplash.com/photo-1583422409516-2895a77efded?auto=format&fit=crop&w=1200&q=80" },
                new Destination { Country = "İsviçre", City = "Zürih", Title = new LocalizedText("İsviçre Alpleri", "Swiss Alps"), ImageUrl = "https://images.unsplash.com/photo-1531366936337-7c912a4589a7?auto=format&fit=crop&w=1200&q=80" }
            });
        }

        private async Task SeedToursAsync(Dictionary<string, Category> cats)
        {
            if (await _context.Tours.Find(_ => true).AnyAsync()) return;

            Category Cat(string tr) => cats.TryGetValue(tr, out var c) ? c : cats.Values.First();

            var tours = new List<Tour>
            {
                BuildTour("Roma & Toskana Keşfi", "Rome & Tuscany Discovery", "İtalya", "Roma", Cat("Kültür Turu"),
                    42500, 6, 5, "Çok Satan", true,
                    "https://images.unsplash.com/photo-1552832230-c0197dd311b5?auto=format&fit=crop&w=1000&q=80",
                    "Roma · Vatikan · Floransa · Pisa · Toskana"),
                BuildTour("Paris & Disneyland Turu", "Paris & Disneyland Tour", "Fransa", "Paris", Cat("Şehir Turu"),
                    38900, 5, 4, "Popüler", true,
                    "https://images.unsplash.com/photo-1502602898657-3e91760cbb34?auto=format&fit=crop&w=1000&q=80",
                    "Paris · Disneyland · Versailles"),
                BuildTour("Amsterdam Kanalları", "Amsterdam Canals", "Hollanda", "Amsterdam", Cat("Şehir Turu"),
                    29900, 4, 3, "", false,
                    "https://images.unsplash.com/photo-1534351590666-13e3e96b5017?auto=format&fit=crop&w=1000&q=80",
                    "Amsterdam · Zaanse Schans · Volendam"),
                BuildTour("Prag & Viyana Kültür Turu", "Prague & Vienna Culture Tour", "Avusturya", "Viyana", Cat("Kültür Turu"),
                    36400, 6, 5, "", true,
                    "https://images.unsplash.com/photo-1541849546-216549ae216d?auto=format&fit=crop&w=1000&q=80",
                    "Prag · Viyana · Bratislava"),
                BuildTour("Barselona Akdeniz Turu", "Barcelona Mediterranean Tour", "İspanya", "Barselona", Cat("Şehir Turu"),
                    34700, 5, 4, "Yeni", false,
                    "https://images.unsplash.com/photo-1583422409516-2895a77efded?auto=format&fit=crop&w=1000&q=80",
                    "Barselona · Montserrat · Sitges"),
                BuildTour("İsviçre Alpleri", "Swiss Alps", "İsviçre", "Zürih", Cat("Doğa & Macera"),
                    58200, 7, 6, "Premium", true,
                    "https://images.unsplash.com/photo-1531366936337-7c912a4589a7?auto=format&fit=crop&w=1000&q=80",
                    "Zürih · Luzern · Interlaken · Jungfrau"),
                BuildTour("Kuzey Işıkları Norveç", "Northern Lights Norway", "Norveç", "Tromsø", Cat("Kış & Kuzey Işıkları"),
                    64900, 6, 5, "Sınırlı Kontenjan", false,
                    "https://images.unsplash.com/photo-1483347756197-71ef80e95f73?auto=format&fit=crop&w=1000&q=80",
                    "Oslo · Tromsø · Fjordlar"),
                BuildTour("Tokyo & Kyoto", "Tokyo & Kyoto", "Japonya", "Tokyo", Cat("Uzak Doğu"),
                    79900, 8, 7, "Premium", true,
                    "https://images.unsplash.com/photo-1540959733332-eab4deabeeaf?auto=format&fit=crop&w=1000&q=80",
                    "Tokyo · Kyoto · Osaka")
            };

            await _context.Tours.InsertManyAsync(tours);
        }

        private static Tour BuildTour(string titleTr, string titleEn, string country, string city, Category cat,
            decimal price, int days, int nights, string badge, bool featured, string cover, string route)
        {
            var start = DateTime.UtcNow.Date.AddDays(30);
            return new Tour
            {
                Title = new LocalizedText(titleTr, titleEn),
                ShortDescription = new LocalizedText(
                    $"{city} ve çevresini keşfedeceğiniz {days} günlük rehberli tur.",
                    $"A {days}-day guided tour exploring {city} and its surroundings."),
                Description = new LocalizedText(
                    $"{titleTr}, {country}'nın en özel rotalarını rehberli geziler ve serbest zaman dengesiyle sunar. Kültür, mimari ve gastronomi bir arada.",
                    $"{titleEn} offers the finest routes of {country} with a balance of guided tours and free time. Culture, architecture and gastronomy combined."),
                Price = price,
                Country = country,
                City = city,
                Route = route,
                CategoryId = cat.Id,
                CategoryName = cat.Name,
                DurationDays = days,
                DurationNights = nights,
                CoverImage = cover,
                Gallery = new List<string>
                {
                    cover,
                    "https://images.unsplash.com/photo-1523906834658-6e24ef2386f9?auto=format&fit=crop&w=800&q=80",
                    "https://images.unsplash.com/photo-1541370976299-4d24ebbc9077?auto=format&fit=crop&w=800&q=80",
                    "https://images.unsplash.com/photo-1522918448933-c7bc4a67dfc1?auto=format&fit=crop&w=800&q=80"
                },
                Highlights = new List<string>
                {
                    $"{city} panoramik şehir turu",
                    "Profesyonel Türkçe rehber",
                    "Merkezi konumda oteller",
                    "Öne çıkan noktalara girişler"
                },
                Includes = new List<string>
                {
                    "Gidiş-dönüş uçak bileti",
                    $"{nights} gece otel konaklaması",
                    "Kahvaltılar",
                    "Havalimanı transferleri",
                    "Profesyonel Türkçe rehberlik"
                },
                Excludes = new List<string>
                {
                    "Müze ve ören yeri giriş ücretleri",
                    "Öğle ve akşam yemekleri",
                    "Kişisel harcamalar",
                    "Seyahat sağlık sigortası"
                },
                Dates = new List<TourDate>
                {
                    new() { StartDate = start, EndDate = start.AddDays(days - 1), Quota = 28, ReservedCount = 4, Status = TourStatus.Active },
                    new() { StartDate = start.AddDays(30), EndDate = start.AddDays(30 + days - 1), Quota = 30, ReservedCount = 0, Status = TourStatus.Active },
                    new() { StartDate = start.AddDays(60), EndDate = start.AddDays(60 + days - 1), Quota = 26, ReservedCount = 6, Status = TourStatus.Active }
                },
                Itinerary = BuildItinerary(days, city),
                StartCity = "İstanbul",
                Transport = "Uçak + Otobüs",
                Accommodation = "4 Yıldızlı Oteller",
                GuideLanguage = "Türkçe",
                Visa = "Schengen Vizesi",
                GroupSize = "Maks. 28 Kişi",
                Status = TourStatus.Active,
                IsFeatured = featured,
                Badge = badge,
                AverageRating = 0,
                ReviewsCount = 0,
                CreatedDate = DateTime.UtcNow
            };
        }

        private static List<ItineraryDay> BuildItinerary(int days, string city)
        {
            var list = new List<ItineraryDay>();
            for (int i = 1; i <= days; i++)
            {
                list.Add(new ItineraryDay
                {
                    DayNumber = i,
                    Title = new LocalizedText(
                        i == 1 ? $"İstanbul → {city}" : $"{i}. Gün — {city} Keşfi",
                        i == 1 ? $"Istanbul → {city}" : $"Day {i} — Exploring {city}"),
                    Description = new LocalizedText(
                        "Rehber eşliğinde şehrin öne çıkan noktalarının gezilmesi ve serbest zaman.",
                        "Guided tour of the city's highlights followed by free time."),
                    City = city,
                    Transport = i == 1 ? "Uçak + Transfer" : "Yürüyüş / Otobüs",
                    Meal = "Kahvaltı"
                });
            }
            return list;
        }

        private async Task SeedInteractionsAsync()
        {
            if (await _context.Comments.Find(_ => true).AnyAsync()) return;

            var tours = await _context.Tours.Find(_ => true).ToListAsync();
            var customer = await _context.Users.Find(u => u.Role == UserRole.Customer).FirstOrDefaultAsync();
            if (tours.Count == 0 || customer == null) return;

            var comments = new List<Comment>();
            var reservations = new List<Reservation>();
            var questions = new List<Question>();
            var rnd = new Random(42);

            foreach (var t in tours)
            {
                int reviewCount = rnd.Next(2, 5);
                for (int i = 0; i < reviewCount; i++)
                {
                    comments.Add(new Comment
                    {
                        TourId = t.Id,
                        TourTitle = t.Title.Tr,
                        UserId = customer.Id,
                        UserFullName = customer.FullName,
                        Rating = rnd.Next(4, 6),
                        Text = "Tur organizasyonu çok başarılıydı, rehberimiz oldukça bilgiliydi. Kesinlikle tavsiye ederim.",
                        CreatedDate = DateTime.UtcNow.AddDays(-rnd.Next(5, 90))
                    });
                }

                var date = t.Dates.First();
                reservations.Add(new Reservation
                {
                    ReservationNo = "TRV-" + rnd.Next(20000, 39999),
                    TourId = t.Id,
                    TourTitle = t.Title.Tr,
                    TourImage = t.CoverImage,
                    Country = t.Country,
                    UserId = customer.Id,
                    FullName = customer.FullName,
                    Email = customer.Email,
                    Phone = customer.Phone,
                    TourDateId = date.Id,
                    StartDate = date.StartDate,
                    EndDate = date.EndDate,
                    AdultCount = 2,
                    ChildCount = rnd.Next(0, 2),
                    TotalPrice = t.Price * 2,
                    Status = (ReservationStatus)rnd.Next(0, 3),
                    CreatedDate = DateTime.UtcNow.AddDays(-rnd.Next(1, 150))
                });

                questions.Add(new Question
                {
                    TourId = t.Id,
                    TourTitle = t.Title.Tr,
                    UserId = customer.Id,
                    UserFullName = customer.FullName,
                    QuestionText = "Havalimanı transferi tur ücretine dahil mi?",
                    IsAnswered = rnd.Next(0, 2) == 1,
                    AnswerText = rnd.Next(0, 2) == 1 ? "Evet, tüm havalimanı transferleri fiyata dahildir." : null,
                    CreatedDate = DateTime.UtcNow.AddDays(-rnd.Next(1, 40))
                });
            }

            await _context.Comments.InsertManyAsync(comments);
            await _context.Reservations.InsertManyAsync(reservations);
            await _context.Questions.InsertManyAsync(questions);

            // Yorumlara göre puan istatistiklerini güncelle
            foreach (var t in tours)
            {
                var tourComments = comments.Where(c => c.TourId == t.Id).ToList();
                if (tourComments.Count == 0) continue;
                var avg = Math.Round(tourComments.Average(c => c.Rating), 1);
                await _context.Tours.UpdateOneAsync(x => x.Id == t.Id,
                    Builders<Tour>.Update
                        .Set(x => x.AverageRating, avg)
                        .Set(x => x.ReviewsCount, tourComments.Count));
            }
        }
    }
}
