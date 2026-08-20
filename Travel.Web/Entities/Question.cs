using Travel.Web.Entities.Common;

namespace Travel.Web.Entities
{
    public class Question : BaseEntity
    {
        public string TourId { get; set; } = string.Empty;
        public string TourTitle { get; set; } = string.Empty;

        public string UserId { get; set; } = string.Empty;
        public string UserFullName { get; set; } = string.Empty;

        public string QuestionText { get; set; } = string.Empty;
        public string? AnswerText { get; set; }
        public bool IsAnswered { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? AnsweredDate { get; set; }
    }
}
