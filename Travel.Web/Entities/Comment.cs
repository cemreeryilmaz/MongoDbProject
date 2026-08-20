using Travel.Web.Entities.Common;

namespace Travel.Web.Entities
{
    public class Comment : BaseEntity
    {
        public string TourId { get; set; } = string.Empty;
        public string TourTitle { get; set; } = string.Empty;

        public string UserId { get; set; } = string.Empty;
        public string UserFullName { get; set; } = string.Empty;

        public int Rating { get; set; } // 1-5
        public string Text { get; set; } = string.Empty;

        public bool IsApproved { get; set; } = true;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
