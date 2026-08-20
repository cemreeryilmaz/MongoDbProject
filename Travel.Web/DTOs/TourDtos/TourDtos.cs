using Travel.Web.Entities;

namespace Travel.Web.DTOs.TourDtos
{
    // Admin tur oluşturma / düzenleme formu için gömülü tarih girişi
    public class TourDateInputDto
    {
        public string? Id { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int Quota { get; set; }
        public int ReservedCount { get; set; }
        public TourStatus Status { get; set; } = TourStatus.Active;
    }

    // Admin gün gün program girişi
    public class ItineraryInputDto
    {
        public int DayNumber { get; set; }
        public string? TitleTr { get; set; }
        public string? TitleEn { get; set; }
        public string? DescriptionTr { get; set; }
        public string? DescriptionEn { get; set; }
        public string? City { get; set; }
        public string? Transport { get; set; }
        public string? Meal { get; set; }
    }

    public class CreateTourDto
    {
        public string? TitleTr { get; set; }
        public string? TitleEn { get; set; }
        public string? ShortDescriptionTr { get; set; }
        public string? ShortDescriptionEn { get; set; }
        public string? DescriptionTr { get; set; }
        public string? DescriptionEn { get; set; }

        public decimal Price { get; set; }
        public string? Country { get; set; }
        public string? City { get; set; }
        public string? Route { get; set; }
        public string? CategoryId { get; set; }
        public string? DestinationId { get; set; }

        public int DurationDays { get; set; }
        public int DurationNights { get; set; }

        public string? CoverImage { get; set; }
        public string? GalleryText { get; set; }
        public string? HighlightsText { get; set; }
        public string? IncludesText { get; set; }
        public string? ExcludesText { get; set; }

        public string? StartCity { get; set; }
        public string? Transport { get; set; }
        public string? Accommodation { get; set; }
        public string? GuideLanguage { get; set; }
        public string? Visa { get; set; }
        public string? GroupSize { get; set; }

        public TourStatus Status { get; set; } = TourStatus.Active;
        public bool IsFeatured { get; set; }
        public string? Badge { get; set; }

        public List<TourDateInputDto> Dates { get; set; } = new();
        public List<ItineraryInputDto> Itinerary { get; set; } = new();
    }

    public class UpdateTourDto : CreateTourDto
    {
        public string? Id { get; set; }
    }

    // Kart / listeleme görünümü
    public class TourCardDto
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int DurationDays { get; set; }
        public int DurationNights { get; set; }
        public string CoverImage { get; set; } = string.Empty;
        public double AverageRating { get; set; }
        public int ReviewsCount { get; set; }
        public string Badge { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public bool IsFavorite { get; set; }
    }

    public class TourDateDto
    {
        public string Id { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Quota { get; set; }
        public int ReservedCount { get; set; }
        public int RemainingQuota { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    public class ItineraryDayDto
    {
        public int DayNumber { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string? Transport { get; set; }
        public string? Meal { get; set; }
    }

    // Tur detay görünümü
    public class ResultTourDto
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Country { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Route { get; set; } = string.Empty;
        public string CategoryId { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string DestinationId { get; set; } = string.Empty;
        public int DurationDays { get; set; }
        public int DurationNights { get; set; }
        public string CoverImage { get; set; } = string.Empty;
        public List<string> Gallery { get; set; } = new();
        public List<string> Highlights { get; set; } = new();
        public List<string> Includes { get; set; } = new();
        public List<string> Excludes { get; set; } = new();
        public List<TourDateDto> Dates { get; set; } = new();
        public List<ItineraryDayDto> Itinerary { get; set; } = new();
        public string StartCity { get; set; } = string.Empty;
        public string Transport { get; set; } = string.Empty;
        public string Accommodation { get; set; } = string.Empty;
        public string GuideLanguage { get; set; } = string.Empty;
        public string Visa { get; set; } = string.Empty;
        public string GroupSize { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public bool IsFeatured { get; set; }
        public string Badge { get; set; } = string.Empty;
        public double AverageRating { get; set; }
        public int ReviewsCount { get; set; }
    }

    // Admin tur tablosu satırı
    public class AdminTourRowDto
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int DurationDays { get; set; }
        public int DurationNights { get; set; }
        public string CoverImage { get; set; } = string.Empty;
        public DateTime? UpcomingDate { get; set; }
        public int Quota { get; set; }
        public int ReservedCount { get; set; }
        public TourStatus Status { get; set; }
    }

    // Arama / filtreleme parametreleri
    public class TourFilterDto
    {
        public string? Search { get; set; }
        public string? Country { get; set; }
        public string? CategoryId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public DateTime? Date { get; set; }
        public double? MinRating { get; set; }
        public string? Sort { get; set; }
    }
}
