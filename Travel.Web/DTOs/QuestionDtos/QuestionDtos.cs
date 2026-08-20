namespace Travel.Web.DTOs.QuestionDtos
{
    public class CreateQuestionDto
    {
        public string? TourId { get; set; }
        public string? QuestionText { get; set; }
    }

    public class AnswerQuestionDto
    {
        public string? Id { get; set; }
        public string? AnswerText { get; set; }
    }

    public class ResultQuestionDto
    {
        public string Id { get; set; } = string.Empty;
        public string TourId { get; set; } = string.Empty;
        public string TourTitle { get; set; } = string.Empty;
        public string UserFullName { get; set; } = string.Empty;
        public string QuestionText { get; set; } = string.Empty;
        public string? AnswerText { get; set; }
        public bool IsAnswered { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? AnsweredDate { get; set; }
    }
}
