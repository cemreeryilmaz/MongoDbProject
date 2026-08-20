using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Travel.Web.Entities.Common;

namespace Travel.Web.Entities
{
    public class Tour : BaseEntity
    {
        // Çok dilli içerikler MongoDB üzerinde gömülü olarak tutulur.
        public LocalizedText Title { get; set; } = new();
        public LocalizedText ShortDescription { get; set; } = new();
        public LocalizedText Description { get; set; } = new();

        public decimal Price { get; set; }
        public string Country { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Route { get; set; } = string.Empty;

        public string CategoryId { get; set; } = string.Empty;
        public LocalizedText CategoryName { get; set; } = new();

        public string DestinationId { get; set; } = string.Empty;

        public int DurationDays { get; set; }
        public int DurationNights { get; set; }

        public string CoverImage { get; set; } = string.Empty;
        public List<string> Gallery { get; set; } = new();

        // Öne çıkan özellikler + fiyata dahil olan / olmayan hizmetler
        public List<string> Highlights { get; set; } = new();
        public List<string> Includes { get; set; } = new();
        public List<string> Excludes { get; set; } = new();

        // Nested: birden fazla tur tarihi ve her tarihe özel kontenjan
        public List<TourDate> Dates { get; set; } = new();

        // Nested: gün gün tur programı
        public List<ItineraryDay> Itinerary { get; set; } = new();

        // Tur bilgileri
        public string StartCity { get; set; } = "İstanbul";
        public string Transport { get; set; } = string.Empty;
        public string Accommodation { get; set; } = string.Empty;
        public string GuideLanguage { get; set; } = "Türkçe";
        public string Visa { get; set; } = string.Empty;
        public string GroupSize { get; set; } = string.Empty;

        [BsonRepresentation(BsonType.String)]
        public TourStatus Status { get; set; } = TourStatus.Active;

        public bool IsFeatured { get; set; }
        public string Badge { get; set; } = string.Empty;

        // Puan istatistikleri (yorumlardan hesaplanıp güncellenir)
        public double AverageRating { get; set; }
        public int ReviewsCount { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }

    // Tur başlangıç tarihi + bağımsız kontenjan
    public class TourDate
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = ObjectId.GenerateNewId().ToString();

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Quota { get; set; }
        public int ReservedCount { get; set; }

        [BsonRepresentation(BsonType.String)]
        public TourStatus Status { get; set; } = TourStatus.Active;

        public int RemainingQuota => Quota - ReservedCount;
    }

    // Gün gün tur programı adımı
    public class ItineraryDay
    {
        public int DayNumber { get; set; }
        public LocalizedText Title { get; set; } = new();
        public LocalizedText Description { get; set; } = new();
        public string City { get; set; } = string.Empty;
        public string? Transport { get; set; }
        public string? Meal { get; set; }
    }
}
