namespace Travel.Web.DTOs.CommentDtos
{
    public class CreateCommentDto
    {
        public string? TourId { get; set; }
        public int Rating { get; set; }
        public string? Text { get; set; }
    }

    public class ResultCommentDto
    {
        public string Id { get; set; } = string.Empty;
        public string TourId { get; set; } = string.Empty;
        public string TourTitle { get; set; } = string.Empty;
        public string UserFullName { get; set; } = string.Empty;
        public int Rating { get; set; }
        public string Text { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
    }

    // Yıldız dağılımı ve ortalama puan
    public class RatingSummaryDto
    {
        public double Average { get; set; }
        public int Total { get; set; }
        public Dictionary<int, int> Counts { get; set; } = new()
        {
            {5,0},{4,0},{3,0},{2,0},{1,0}
        };

        public int PercentFor(int star) =>
            Total == 0 ? 0 : (int)Math.Round(Counts.GetValueOrDefault(star) * 100.0 / Total);
    }
}
