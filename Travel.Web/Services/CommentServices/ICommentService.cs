using Travel.Web.DTOs.CommentDtos;

namespace Travel.Web.Services.CommentServices
{
    public interface ICommentService
    {
        Task CreateAsync(CreateCommentDto dto, string userId, string userFullName);
        Task<List<ResultCommentDto>> GetByTourAsync(string tourId);
        Task<List<ResultCommentDto>> GetByUserAsync(string userId);
        Task<RatingSummaryDto> GetRatingSummaryAsync(string tourId);
        Task DeleteAsync(string id);
        Task<List<ResultCommentDto>> GetRecentAsync(int take = 5);

        // Aggregation: ortalama tur puanı (tüm turlar genel ortalaması)
        Task<double> GetOverallAverageRatingAsync();
    }
}
