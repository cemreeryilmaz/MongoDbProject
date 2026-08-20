using MongoDB.Driver;
using Travel.Web.Context;
using Travel.Web.DTOs.QuestionDtos;
using Travel.Web.Entities;
using Travel.Web.Services.TourServices;

namespace Travel.Web.Services.QuestionServices
{
    public class QuestionService : IQuestionService
    {
        private readonly MongoDbContext _context;
        private readonly ITourService _tourService;

        public QuestionService(MongoDbContext context, ITourService tourService)
        {
            _context = context;
            _tourService = tourService;
        }

        public async Task CreateAsync(CreateQuestionDto dto, string userId, string userFullName)
        {
            var tour = await _tourService.GetEntityAsync(dto.TourId ?? string.Empty);
            var question = new Question
            {
                TourId = dto.TourId ?? string.Empty,
                TourTitle = tour?.Title.Tr ?? string.Empty,
                UserId = userId,
                UserFullName = userFullName,
                QuestionText = dto.QuestionText ?? string.Empty,
                IsAnswered = false,
                CreatedDate = DateTime.UtcNow
            };
            await _context.Questions.InsertOneAsync(question);
        }

        public async Task<List<ResultQuestionDto>> GetByTourAsync(string tourId, bool onlyAnswered = true)
        {
            var builder = Builders<Question>.Filter;
            var f = builder.Eq(x => x.TourId, tourId);
            if (onlyAnswered) f &= builder.Eq(x => x.IsAnswered, true);
            var list = await _context.Questions.Find(f).SortByDescending(x => x.CreatedDate).ToListAsync();
            return list.Select(Map).ToList();
        }

        public async Task<List<ResultQuestionDto>> GetByUserAsync(string userId)
        {
            var list = await _context.Questions
                .Find(x => x.UserId == userId)
                .SortByDescending(x => x.CreatedDate)
                .ToListAsync();
            return list.Select(Map).ToList();
        }

        public async Task<List<ResultQuestionDto>> GetUnansweredAsync()
        {
            var list = await _context.Questions
                .Find(x => !x.IsAnswered)
                .SortByDescending(x => x.CreatedDate)
                .ToListAsync();
            return list.Select(Map).ToList();
        }

        public async Task AnswerAsync(AnswerQuestionDto dto)
        {
            var update = Builders<Question>.Update
                .Set(x => x.AnswerText, dto.AnswerText ?? string.Empty)
                .Set(x => x.IsAnswered, true)
                .Set(x => x.AnsweredDate, DateTime.UtcNow);
            await _context.Questions.UpdateOneAsync(x => x.Id == dto.Id, update);
        }

        public async Task DeleteAsync(string id) =>
            await _context.Questions.DeleteOneAsync(x => x.Id == id);

        public async Task<long> CountUnansweredAsync() =>
            await _context.Questions.CountDocumentsAsync(x => !x.IsAnswered);

        private static ResultQuestionDto Map(Question q) => new()
        {
            Id = q.Id,
            TourId = q.TourId,
            TourTitle = q.TourTitle,
            UserFullName = q.UserFullName,
            QuestionText = q.QuestionText,
            AnswerText = q.AnswerText,
            IsAnswered = q.IsAnswered,
            CreatedDate = q.CreatedDate,
            AnsweredDate = q.AnsweredDate
        };
    }
}
