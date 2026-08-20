using Travel.Web.DTOs.ReservationDtos;
using Travel.Web.Entities;

namespace Travel.Web.Services.ReservationServices
{
    public interface IReservationService
    {
        Task<(bool Success, string Message)> CreateAsync(CreateReservationDto dto, string userId);
        Task<List<ResultReservationDto>> GetByUserAsync(string userId);
        Task<List<ResultReservationDto>> GetFilteredAsync(ReservationFilterDto filter);
        Task<ResultReservationDto?> GetByIdAsync(string id);
        Task SetStatusAsync(string id, ReservationStatus status);

        // Tur katılımcı raporu için (tur + opsiyonel tarih filtresi)
        Task<List<Reservation>> GetParticipantsAsync(string tourId, string? tourDateId = null);

        Task<long> CountAllAsync();
        Task<long> CountThisMonthAsync();

        // Aggregation: son 6 aylık rezervasyon sayıları
        Task<List<MonthlyReservationDto>> GetMonthlyCountsAsync(int months = 6);

        // Aggregation: en yüksek gelir sağlayan tur
        Task<(string TourTitle, decimal Revenue)?> GetHighestRevenueTourAsync();

        // Aggregation: en çok rezervasyon alan tur
        Task<(string TourTitle, int Count)?> GetMostReservedTourAsync();
    }

    public class MonthlyReservationDto
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public string Label { get; set; } = string.Empty;
        public int Count { get; set; }
    }
}
