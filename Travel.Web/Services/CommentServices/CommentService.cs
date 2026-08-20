using MongoDB.Bson;
using MongoDB.Driver;
using Travel.Web.Context;
using Travel.Web.DTOs.CommentDtos;
using Travel.Web.Entities;
using Travel.Web.Services.TourServices;

namespace Travel.Web.Services.CommentServices
{
    public class CommentService : ICommentService
    {
        private readonly MongoDbContext _context;
        private readonly ITourService _tourService;

        public CommentService(MongoDbContext context, ITourService tourService)
        {
            _context = context;
            _tourService = tourService;
        }

        public async Task CreateAsync(CreateCommentDto dto, string userId, string userFullName)
        {
            var tour = await _tourService.GetEntityAsync(dto.TourId ?? string.Empty);
            var comment = new Comment
            {
                TourId = dto.TourId ?? string.Empty,
                TourTitle = tour?.Title.Tr ?? string.Empty,
                UserId = userId,
                UserFullName = userFullName,
                Rating = Math.Clamp(dto.Rating, 1, 5),
                Text = dto.Text ?? string.Empty,
                CreatedDate = DateTime.UtcNow
            };
            await _context.Comments.InsertOneAsync(comment);
            await _tourService.RecalculateRatingAsync(comment.TourId);
        }

        public async Task<List<ResultCommentDto>> GetByTourAsync(string tourId)
        {
            var list = await _context.Comments
                .Find(x => x.TourId == tourId)
                .SortByDescending(x => x.CreatedDate)
                .ToListAsync();
            return list.Select(Map).ToList();
        }

        public async Task<List<ResultCommentDto>> GetByUserAsync(string userId)
        {
            var list = await _context.Comments
                .Find(x => x.UserId == userId)
                .SortByDescending(x => x.CreatedDate)
                .ToListAsync();
            return list.Select(Map).ToList();
        }

        public async Task<RatingSummaryDto> GetRatingSummaryAsync(string tourId)
        {
            var list = await _context.Comments.Find(x => x.TourId == tourId).ToListAsync();
            var summary = new RatingSummaryDto
            {
                Total = list.Count,
                Average = list.Count > 0 ? Math.Round(list.Average(x => x.Rating), 1) : 0
            };
            for (int star = 1; star <= 5; star++)
                summary.Counts[star] = list.Count(x => x.Rating == star);
            return summary;
        }

        public async Task DeleteAsync(string id)
        {
            var comment = await _context.Comments.Find(x => x.Id == id).FirstOrDefaultAsync();
            await _context.Comments.DeleteOneAsync(x => x.Id == id);
            if (comment != null)
                await _tourService.RecalculateRatingAsync(comment.TourId);
        }

        public async Task<List<ResultCommentDto>> GetRecentAsync(int take = 5)
        {
            var list = await _context.Comments
                .Find(_ => true)
                .SortByDescending(x => x.CreatedDate)
                .Limit(take)
                .ToListAsync();
            return list.Select(Map).ToList();
        }

        public async Task<double> GetOverallAverageRatingAsync()
        {
            var pipeline = new[]
            {
                new BsonDocument("$group", new BsonDocument
                {
                    { "_id", BsonNull.Value },
                    { "avg", new BsonDocument("$avg", "$Rating") }
                })
            };
            var res = await _context.Comments.Aggregate<BsonDocument>(pipeline).FirstOrDefaultAsync();
            return res == null || res["avg"].IsBsonNull ? 0 : Math.Round(res["avg"].ToDouble(), 1);
        }

        private static ResultCommentDto Map(Comment c) => new()
        {
            Id = c.Id,
            TourId = c.TourId,
            TourTitle = c.TourTitle,
            UserFullName = c.UserFullName,
            Rating = c.Rating,
            Text = c.Text,
            CreatedDate = c.CreatedDate
        };
    }
}
