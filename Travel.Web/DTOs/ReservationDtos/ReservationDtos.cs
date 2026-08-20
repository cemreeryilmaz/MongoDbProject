using Travel.Web.Entities;

namespace Travel.Web.DTOs.ReservationDtos
{
    public class CreateReservationDto
    {
        public string? TourId { get; set; }
        public string? TourDateId { get; set; }
        public int AdultCount { get; set; } = 1;
        public int ChildCount { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
    }

    public class ResultReservationDto
    {
        public string Id { get; set; } = string.Empty;
        public string ReservationNo { get; set; } = string.Empty;
        public string TourId { get; set; } = string.Empty;
        public string TourTitle { get; set; } = string.Empty;
        public string TourImage { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int AdultCount { get; set; }
        public int ChildCount { get; set; }
        public int TotalGuests { get; set; }
        public decimal TotalPrice { get; set; }
        public ReservationStatus Status { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class ReservationFilterDto
    {
        public string? TourId { get; set; }
        public string? UserId { get; set; }
        public DateTime? Date { get; set; }
        public ReservationStatus? Status { get; set; }
    }
}
