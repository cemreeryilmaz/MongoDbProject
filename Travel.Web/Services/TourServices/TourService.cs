using MongoDB.Bson;
using MongoDB.Driver;
using Travel.Web.Context;
using Travel.Web.DTOs.TourDtos;
using Travel.Web.Entities;
using Travel.Web.Entities.Common;
using Travel.Web.Helpers;

namespace Travel.Web.Services.TourServices
{
    public class TourService : ITourService
    {
        private readonly MongoDbContext _context;

        public TourService(MongoDbContext context)
        {
            _context = context;
        }

        // ---------------- LISTING / FILTERING ----------------
        public async Task<List<TourCardDto>> GetCardsAsync(TourFilterDto filter, string? userId = null)
        {
            var builder = Builders<Tour>.Filter;
            var f = builder.Ne(x => x.Status, TourStatus.Draft);

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var regex = new BsonRegularExpression(filter.Search, "i");
                f &= builder.Or(
                    builder.Regex("Title.Tr", regex),
                    builder.Regex("Title.En", regex),
                    builder.Regex(x => x.Country, regex),
                    builder.Regex(x => x.City, regex));
            }
            if (!string.IsNullOrWhiteSpace(filter.Country))
                f &= builder.Eq(x => x.Country, filter.Country);
            if (!string.IsNullOrWhiteSpace(filter.CategoryId))
                f &= builder.Eq(x => x.CategoryId, filter.CategoryId);
            if (filter.MinPrice.HasValue)
                f &= builder.Gte(x => x.Price, filter.MinPrice.Value);
            if (filter.MaxPrice.HasValue)
                f &= builder.Lte(x => x.Price, filter.MaxPrice.Value);
            if (filter.MinRating.HasValue)
                f &= builder.Gte(x => x.AverageRating, filter.MinRating.Value);

            var query = _context.Tours.Find(f);
            query = (filter.Sort) switch
            {
                "puan" => query.SortByDescending(x => x.AverageRating),
                "fiyat-artan" => query.SortBy(x => x.Price),
                "fiyat-azalan" => query.SortByDescending(x => x.Price),
                "yeni" => query.SortByDescending(x => x.CreatedDate),
                _ => query.SortByDescending(x => x.ReviewsCount)
            };

            var tours = await query.ToListAsync();

            if (filter.Date.HasValue)
            {
                tours = tours.Where(t => t.Dates.Any(d => d.StartDate.Date >= filter.Date.Value.Date)).ToList();
            }

            var favIds = await GetFavoriteIdsAsync(userId);
            var lang = CultureHelper.CurrentLang;
            return tours.Select(t => MapCard(t, lang, favIds)).ToList();
        }

        public async Task<List<TourCardDto>> GetPopularAsync(int take = 6, string? userId = null)
        {
            // Aggregation: en çok rezervasyon alan turlar
            var pipeline = new[]
            {
                new BsonDocument("$group", new BsonDocument
                {
                    { "_id", "$TourId" },
                    { "count", new BsonDocument("$sum", 1) }
                }),
                new BsonDocument("$sort", new BsonDocument("count", -1)),
                new BsonDocument("$limit", take)
            };

            var grouped = await _context.Reservations.Aggregate<BsonDocument>(pipeline).ToListAsync();
            var orderedIds = grouped
                .Where(g => !g["_id"].IsBsonNull)
                .Select(g => g["_id"].AsString)
                .ToList();

            var lang = CultureHelper.CurrentLang;
            var favIds = await GetFavoriteIdsAsync(userId);

            if (orderedIds.Count > 0)
            {
                var tours = await _context.Tours
                    .Find(t => orderedIds.Contains(t.Id) && t.Status != TourStatus.Draft)
                    .ToListAsync();
                var ordered = orderedIds
                    .Select(id => tours.FirstOrDefault(t => t.Id == id))
                    .Where(t => t != null)!
                    .Select(t => MapCard(t!, lang, favIds))
                    .ToList();
                if (ordered.Count >= take) return ordered;

                // Rezervasyon azsa kalanları en çok yorum alanlarla tamamla
                var fill = await _context.Tours
                    .Find(t => t.Status != TourStatus.Draft && !orderedIds.Contains(t.Id))
                    .SortByDescending(t => t.ReviewsCount)
                    .Limit(take - ordered.Count)
                    .ToListAsync();
                ordered.AddRange(fill.Select(t => MapCard(t, lang, favIds)));
                return ordered;
            }

            var fallback = await _context.Tours
                .Find(t => t.Status != TourStatus.Draft)
                .SortByDescending(t => t.ReviewsCount)
                .Limit(take)
                .ToListAsync();
            return fallback.Select(t => MapCard(t, lang, favIds)).ToList();
        }

        public async Task<List<TourCardDto>> GetFeaturedAsync(int take = 6, string? userId = null)
        {
            var tours = await _context.Tours
                .Find(t => t.IsFeatured && t.Status == TourStatus.Active)
                .Limit(take)
                .ToListAsync();

            if (tours.Count == 0)
            {
                tours = await _context.Tours
                    .Find(t => t.Status == TourStatus.Active)
                    .SortByDescending(t => t.AverageRating)
                    .Limit(take)
                    .ToListAsync();
            }

            var favIds = await GetFavoriteIdsAsync(userId);
            var lang = CultureHelper.CurrentLang;
            return tours.Select(t => MapCard(t, lang, favIds)).ToList();
        }

        public async Task<List<TourCardDto>> GetSimilarAsync(string tourId, int take = 3)
        {
            var tour = await GetEntityAsync(tourId);
            if (tour == null) return new();
            var tours = await _context.Tours
                .Find(t => t.Id != tourId && t.CategoryId == tour.CategoryId && t.Status != TourStatus.Draft)
                .Limit(take)
                .ToListAsync();
            if (tours.Count < take)
            {
                var extra = await _context.Tours
                    .Find(t => t.Id != tourId && t.Status != TourStatus.Draft)
                    .Limit(take)
                    .ToListAsync();
                tours = tours.Concat(extra).DistinctBy(t => t.Id).Take(take).ToList();
            }
            var lang = CultureHelper.CurrentLang;
            return tours.Select(t => MapCard(t, lang, new HashSet<string>())).ToList();
        }

        // ---------------- DETAIL ----------------
        public async Task<ResultTourDto?> GetDetailAsync(string id)
        {
            var t = await GetEntityAsync(id);
            if (t == null) return null;
            var lang = CultureHelper.CurrentLang;
            return new ResultTourDto
            {
                Id = t.Id,
                Title = t.Title.Get(lang),
                ShortDescription = t.ShortDescription.Get(lang),
                Description = t.Description.Get(lang),
                Price = t.Price,
                Country = t.Country,
                City = t.City,
                Route = t.Route,
                CategoryId = t.CategoryId,
                CategoryName = t.CategoryName.Get(lang),
                DestinationId = t.DestinationId,
                DurationDays = t.DurationDays,
                DurationNights = t.DurationNights,
                CoverImage = t.CoverImage,
                Gallery = t.Gallery,
                Highlights = t.Highlights,
                Includes = t.Includes,
                Excludes = t.Excludes,
                Dates = t.Dates.Select(d => new TourDateDto
                {
                    Id = d.Id,
                    StartDate = d.StartDate,
                    EndDate = d.EndDate,
                    Quota = d.Quota,
                    ReservedCount = d.ReservedCount,
                    RemainingQuota = d.RemainingQuota,
                    Status = d.Status.ToString()
                }).ToList(),
                Itinerary = t.Itinerary.OrderBy(i => i.DayNumber).Select(i => new ItineraryDayDto
                {
                    DayNumber = i.DayNumber,
                    Title = i.Title.Get(lang),
                    Description = i.Description.Get(lang),
                    City = i.City,
                    Transport = i.Transport,
                    Meal = i.Meal
                }).ToList(),
                StartCity = t.StartCity,
                Transport = t.Transport,
                Accommodation = t.Accommodation,
                GuideLanguage = t.GuideLanguage,
                Visa = t.Visa,
                GroupSize = t.GroupSize,
                Status = t.Status.ToString(),
                IsFeatured = t.IsFeatured,
                Badge = t.Badge,
                AverageRating = t.AverageRating,
                ReviewsCount = t.ReviewsCount
            };
        }

        public async Task<Tour?> GetEntityAsync(string id) =>
            await _context.Tours.Find(x => x.Id == id).FirstOrDefaultAsync();

        public async Task<UpdateTourDto?> GetForUpdateAsync(string id)
        {
            var t = await GetEntityAsync(id);
            if (t == null) return null;
            return new UpdateTourDto
            {
                Id = t.Id,
                TitleTr = t.Title.Tr,
                TitleEn = t.Title.En,
                ShortDescriptionTr = t.ShortDescription.Tr,
                ShortDescriptionEn = t.ShortDescription.En,
                DescriptionTr = t.Description.Tr,
                DescriptionEn = t.Description.En,
                Price = t.Price,
                Country = t.Country,
                City = t.City,
                Route = t.Route,
                CategoryId = t.CategoryId,
                DestinationId = t.DestinationId,
                DurationDays = t.DurationDays,
                DurationNights = t.DurationNights,
                CoverImage = t.CoverImage,
                GalleryText = string.Join("\n", t.Gallery),
                HighlightsText = string.Join("\n", t.Highlights),
                IncludesText = string.Join("\n", t.Includes),
                ExcludesText = string.Join("\n", t.Excludes),
                StartCity = t.StartCity,
                Transport = t.Transport,
                Accommodation = t.Accommodation,
                GuideLanguage = t.GuideLanguage,
                Visa = t.Visa,
                GroupSize = t.GroupSize,
                Status = t.Status,
                IsFeatured = t.IsFeatured,
                Badge = t.Badge,
                Dates = t.Dates.Select(d => new TourDateInputDto
                {
                    Id = d.Id,
                    StartDate = d.StartDate,
                    EndDate = d.EndDate,
                    Quota = d.Quota,
                    ReservedCount = d.ReservedCount,
                    Status = d.Status
                }).ToList(),
                Itinerary = t.Itinerary.Select(i => new ItineraryInputDto
                {
                    DayNumber = i.DayNumber,
                    TitleTr = i.Title.Tr,
                    TitleEn = i.Title.En,
                    DescriptionTr = i.Description.Tr,
                    DescriptionEn = i.Description.En,
                    City = i.City,
                    Transport = i.Transport,
                    Meal = i.Meal
                }).ToList()
            };
        }

        // ---------------- ADMIN ROWS ----------------
        public async Task<List<AdminTourRowDto>> GetAdminRowsAsync(TourFilterDto filter)
        {
            var builder = Builders<Tour>.Filter;
            var f = builder.Empty;

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var regex = new BsonRegularExpression(filter.Search, "i");
                f &= builder.Or(
                    builder.Regex("Title.Tr", regex),
                    builder.Regex("Title.En", regex),
                    builder.Regex(x => x.Country, regex));
            }
            if (!string.IsNullOrWhiteSpace(filter.Country))
                f &= builder.Eq(x => x.Country, filter.Country);
            if (!string.IsNullOrWhiteSpace(filter.CategoryId))
                f &= builder.Eq(x => x.CategoryId, filter.CategoryId);
            if (!string.IsNullOrWhiteSpace(filter.Sort) && Enum.TryParse<TourStatus>(filter.Sort, out var st))
                f &= builder.Eq(x => x.Status, st);

            var tours = await _context.Tours.Find(f).SortByDescending(x => x.CreatedDate).ToListAsync();
            var lang = CultureHelper.CurrentLang;

            return tours.Select(t =>
            {
                var upcoming = t.Dates
                    .Where(d => d.StartDate.Date >= DateTime.UtcNow.Date)
                    .OrderBy(d => d.StartDate)
                    .FirstOrDefault() ?? t.Dates.OrderByDescending(d => d.StartDate).FirstOrDefault();

                return new AdminTourRowDto
                {
                    Id = t.Id,
                    Title = t.Title.Get(lang),
                    Country = t.Country,
                    CategoryName = t.CategoryName.Get(lang),
                    Price = t.Price,
                    DurationDays = t.DurationDays,
                    DurationNights = t.DurationNights,
                    CoverImage = t.CoverImage,
                    UpcomingDate = upcoming?.StartDate,
                    Quota = t.Dates.Sum(d => d.Quota),
                    ReservedCount = t.Dates.Sum(d => d.ReservedCount),
                    Status = t.Status
                };
            }).ToList();
        }

        // ---------------- CRUD ----------------
        public async Task CreateAsync(CreateTourDto dto)
        {
            var tour = new Tour();
            ApplyDto(tour, dto);
            tour.CreatedDate = DateTime.UtcNow;
            await AttachCategoryName(tour);
            await _context.Tours.InsertOneAsync(tour);
        }

        public async Task UpdateAsync(UpdateTourDto dto)
        {
            var tour = await GetEntityAsync(dto.Id!);
            if (tour == null) return;
            ApplyDto(tour, dto);
            await AttachCategoryName(tour);
            await _context.Tours.ReplaceOneAsync(x => x.Id == tour.Id, tour);
        }

        public async Task DeleteAsync(string id) =>
            await _context.Tours.DeleteOneAsync(x => x.Id == id);

        public async Task ToggleStatusAsync(string id)
        {
            var tour = await GetEntityAsync(id);
            if (tour == null) return;
            var newStatus = tour.Status == TourStatus.Active ? TourStatus.Passive : TourStatus.Active;
            await _context.Tours.UpdateOneAsync(x => x.Id == id,
                Builders<Tour>.Update.Set(x => x.Status, newStatus));
        }

        // ---------------- QUOTA ----------------
        public async Task<bool> TryReserveQuotaAsync(string tourId, string tourDateId, int seats)
        {
            var tour = await GetEntityAsync(tourId);
            var date = tour?.Dates.FirstOrDefault(d => d.Id == tourDateId);
            if (tour == null || date == null) return false;
            if (date.RemainingQuota < seats || date.RemainingQuota <= 0) return false;

            var filter = Builders<Tour>.Filter.And(
                Builders<Tour>.Filter.Eq(x => x.Id, tourId),
                Builders<Tour>.Filter.ElemMatch(x => x.Dates, d => d.Id == tourDateId));
            var update = Builders<Tour>.Update.Inc("Dates.$.ReservedCount", seats);
            var res = await _context.Tours.UpdateOneAsync(filter, update);
            return res.ModifiedCount > 0;
        }

        public async Task ReleaseQuotaAsync(string tourId, string tourDateId, int seats)
        {
            var filter = Builders<Tour>.Filter.And(
                Builders<Tour>.Filter.Eq(x => x.Id, tourId),
                Builders<Tour>.Filter.ElemMatch(x => x.Dates, d => d.Id == tourDateId));
            var update = Builders<Tour>.Update.Inc("Dates.$.ReservedCount", -seats);
            await _context.Tours.UpdateOneAsync(filter, update);
        }

        // ---------------- RATING ----------------
        public async Task RecalculateRatingAsync(string tourId)
        {
            var comments = await _context.Comments.Find(c => c.TourId == tourId).ToListAsync();
            double avg = comments.Count > 0 ? Math.Round(comments.Average(c => c.Rating), 1) : 0;
            var update = Builders<Tour>.Update
                .Set(x => x.AverageRating, avg)
                .Set(x => x.ReviewsCount, comments.Count);
            await _context.Tours.UpdateOneAsync(x => x.Id == tourId, update);
        }

        // ---------------- STATS ----------------
        public async Task<long> CountAllAsync() =>
            await _context.Tours.CountDocumentsAsync(_ => true);

        public async Task<long> CountByStatusAsync(TourStatus status) =>
            await _context.Tours.CountDocumentsAsync(x => x.Status == status);

        public async Task<Dictionary<string, int>> GetCategoryTourCountsAsync()
        {
            var pipeline = new[]
            {
                new BsonDocument("$group", new BsonDocument
                {
                    { "_id", "$CategoryName.Tr" },
                    { "count", new BsonDocument("$sum", 1) }
                }),
                new BsonDocument("$sort", new BsonDocument("count", -1))
            };
            var grouped = await _context.Tours.Aggregate<BsonDocument>(pipeline).ToListAsync();
            return grouped.ToDictionary(
                g => g["_id"].IsBsonNull ? "-" : g["_id"].AsString,
                g => g["count"].ToInt32());
        }

        // ---------------- HELPERS ----------------
        private async Task<HashSet<string>> GetFavoriteIdsAsync(string? userId)
        {
            if (string.IsNullOrEmpty(userId)) return new HashSet<string>();
            var favs = await _context.Favorites.Find(x => x.UserId == userId).ToListAsync();
            return favs.Select(x => x.TourId).ToHashSet();
        }

        private static TourCardDto MapCard(Tour t, string lang, HashSet<string> favIds) => new()
        {
            Id = t.Id,
            Title = t.Title.Get(lang),
            Country = t.Country,
            CategoryName = t.CategoryName.Get(lang),
            Price = t.Price,
            DurationDays = t.DurationDays,
            DurationNights = t.DurationNights,
            CoverImage = t.CoverImage,
            AverageRating = t.AverageRating,
            ReviewsCount = t.ReviewsCount,
            Badge = t.Badge,
            Status = t.Status.ToString(),
            IsFavorite = favIds.Contains(t.Id)
        };

        private static List<string> SplitLines(string? text) =>
            string.IsNullOrWhiteSpace(text)
                ? new List<string>()
                : text.Replace("\r", "").Split('\n')
                      .Select(x => x.Trim())
                      .Where(x => x.Length > 0)
                      .ToList();

        private static void ApplyDto(Tour tour, CreateTourDto dto)
        {
            tour.Title = new LocalizedText(dto.TitleTr ?? string.Empty, dto.TitleEn ?? string.Empty);
            tour.ShortDescription = new LocalizedText(dto.ShortDescriptionTr ?? string.Empty, dto.ShortDescriptionEn ?? string.Empty);
            tour.Description = new LocalizedText(dto.DescriptionTr ?? string.Empty, dto.DescriptionEn ?? string.Empty);
            tour.Price = dto.Price;
            tour.Country = dto.Country ?? string.Empty;
            tour.City = dto.City ?? string.Empty;
            tour.Route = dto.Route ?? string.Empty;
            tour.CategoryId = dto.CategoryId ?? string.Empty;
            tour.DestinationId = dto.DestinationId ?? string.Empty;
            tour.DurationDays = dto.DurationDays;
            tour.DurationNights = dto.DurationNights;
            tour.CoverImage = dto.CoverImage ?? string.Empty;
            tour.Gallery = SplitLines(dto.GalleryText);
            tour.Highlights = SplitLines(dto.HighlightsText);
            tour.Includes = SplitLines(dto.IncludesText);
            tour.Excludes = SplitLines(dto.ExcludesText);
            tour.StartCity = dto.StartCity ?? "İstanbul";
            tour.Transport = dto.Transport ?? string.Empty;
            tour.Accommodation = dto.Accommodation ?? string.Empty;
            tour.GuideLanguage = dto.GuideLanguage ?? "Türkçe";
            tour.Visa = dto.Visa ?? string.Empty;
            tour.GroupSize = dto.GroupSize ?? string.Empty;
            tour.Status = dto.Status;
            tour.IsFeatured = dto.IsFeatured;
            tour.Badge = dto.Badge ?? string.Empty;

            tour.Dates = (dto.Dates ?? new())
                .Where(d => d.StartDate.HasValue)
                .Select(d => new TourDate
                {
                    Id = string.IsNullOrWhiteSpace(d.Id) ? ObjectId.GenerateNewId().ToString() : d.Id,
                    StartDate = d.StartDate!.Value,
                    EndDate = d.EndDate ?? d.StartDate!.Value,
                    Quota = d.Quota,
                    ReservedCount = d.ReservedCount,
                    Status = d.Status
                }).ToList();

            var dayIndex = 0;
            tour.Itinerary = (dto.Itinerary ?? new())
                .Where(i => !string.IsNullOrWhiteSpace(i.TitleTr) || !string.IsNullOrWhiteSpace(i.TitleEn))
                .Select(i => new ItineraryDay
                {
                    DayNumber = ++dayIndex,
                    Title = new LocalizedText(i.TitleTr ?? string.Empty, i.TitleEn ?? string.Empty),
                    Description = new LocalizedText(i.DescriptionTr ?? string.Empty, i.DescriptionEn ?? string.Empty),
                    City = i.City ?? string.Empty,
                    Transport = i.Transport,
                    Meal = i.Meal
                }).ToList();
        }

        private async Task AttachCategoryName(Tour tour)
        {
            if (string.IsNullOrWhiteSpace(tour.CategoryId)) return;
            var cat = await _context.Categories.Find(c => c.Id == tour.CategoryId).FirstOrDefaultAsync();
            if (cat != null) tour.CategoryName = cat.Name;
        }
    }
}
