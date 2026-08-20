using MongoDB.Driver;
using Travel.Web.Context;
using Travel.Web.DTOs.TourDtos;
using Travel.Web.Entities;
using Travel.Web.Helpers;

namespace Travel.Web.Services.FavoriteServices
{
    public class FavoriteService : IFavoriteService
    {
        private readonly MongoDbContext _context;

        public FavoriteService(MongoDbContext context)
        {
            _context = context;
        }

        // Favoriye ekle/çıkar; sonuç: artık favori mi?
        public async Task<bool> ToggleAsync(string userId, string tourId)
        {
            var existing = await _context.Favorites
                .Find(x => x.UserId == userId && x.TourId == tourId)
                .FirstOrDefaultAsync();

            if (existing != null)
            {
                await _context.Favorites.DeleteOneAsync(x => x.Id == existing.Id);
                return false;
            }

            await _context.Favorites.InsertOneAsync(new Favorite
            {
                UserId = userId,
                TourId = tourId,
                CreatedDate = DateTime.UtcNow
            });
            return true;
        }

        public async Task<bool> IsFavoriteAsync(string userId, string tourId) =>
            await _context.Favorites.Find(x => x.UserId == userId && x.TourId == tourId).AnyAsync();

        public async Task<List<TourCardDto>> GetByUserAsync(string userId)
        {
            var favs = await _context.Favorites.Find(x => x.UserId == userId).ToListAsync();
            var ids = favs.Select(x => x.TourId).ToList();
            if (ids.Count == 0) return new();

            var tours = await _context.Tours.Find(t => ids.Contains(t.Id)).ToListAsync();
            var lang = CultureHelper.CurrentLang;
            return tours.Select(t => new TourCardDto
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
                IsFavorite = true
            }).ToList();
        }

        public async Task<long> CountByUserAsync(string userId) =>
            await _context.Favorites.CountDocumentsAsync(x => x.UserId == userId);
    }
}
