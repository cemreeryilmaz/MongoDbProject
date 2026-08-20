using Travel.Web.DTOs.QuestionDtos;

namespace Travel.Web.Services.QuestionServices
{
    public interface IQuestionService
    {
        Task CreateAsync(CreateQuestionDto dto, string userId, string userFullName);
        Task<List<ResultQuestionDto>> GetByTourAsync(string tourId, bool onlyAnswered = true);
        Task<List<ResultQuestionDto>> GetByUserAsync(string userId);
        Task<List<ResultQuestionDto>> GetUnansweredAsync();
        Task AnswerAsync(AnswerQuestionDto dto);
        Task DeleteAsync(string id);
        Task<long> CountUnansweredAsync();
    }
}
