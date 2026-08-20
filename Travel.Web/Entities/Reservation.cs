using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Travel.Web.Entities.Common;

namespace Travel.Web.Entities
{
    public class Reservation : BaseEntity
    {
        public string ReservationNo { get; set; } = string.Empty;

        public string TourId { get; set; } = string.Empty;
        public string TourTitle { get; set; } = string.Empty;
        public string TourImage { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;

        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;

        public string TourDateId { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public int AdultCount { get; set; }
        public int ChildCount { get; set; }
        public int TotalGuests => AdultCount + ChildCount;

        public decimal TotalPrice { get; set; }

        [BsonRepresentation(BsonType.String)]
        public ReservationStatus Status { get; set; } = ReservationStatus.Pending;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
