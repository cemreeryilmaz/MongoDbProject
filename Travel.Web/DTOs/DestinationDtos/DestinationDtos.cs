namespace Travel.Web.DTOs.DestinationDtos
{
    public class CreateDestinationDto
    {
        public string? Country { get; set; }
        public string? City { get; set; }
        public string? TitleTr { get; set; }
        public string? TitleEn { get; set; }
        public string? ImageUrl { get; set; }
    }

    public class UpdateDestinationDto
    {
        public string? Id { get; set; }
        public string? Country { get; set; }
        public string? City { get; set; }
        public string? TitleTr { get; set; }
        public string? TitleEn { get; set; }
        public string? ImageUrl { get; set; }
    }

    public class ResultDestinationDto
    {
        public string Id { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public int TourCount { get; set; }
        public int ReservationCount { get; set; }
    }
}
