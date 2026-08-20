using Travel.Web.DTOs.TourDtos;
using Travel.Web.Entities;

namespace Travel.Web.Services.TourServices
{
    public interface ITourService
    {
        Task<List<TourCardDto>> GetCardsAsync(TourFilterDto filter, string? userId = null);
        Task<List<TourCardDto>> GetPopularAsync(int take = 6, string? userId = null);
        Task<List<TourCardDto>> GetFeaturedAsync(int take = 6, string? userId = null);
        Task<List<TourCardDto>> GetSimilarAsync(string tourId, int take = 3);

        Task<ResultTourDto?> GetDetailAsync(string id);
        Task<Tour?> GetEntityAsync(string id);
        Task<UpdateTourDto?> GetForUpdateAsync(string id);

        Task<List<AdminTourRowDto>> GetAdminRowsAsync(TourFilterDto filter);

        Task CreateAsync(CreateTourDto dto);
        Task UpdateAsync(UpdateTourDto dto);
        Task DeleteAsync(string id);
        Task ToggleStatusAsync(string id);

        // Rezervasyon sonrası kontenjan azaltma (kontenjan 0 ise false döner)
        Task<bool> TryReserveQuotaAsync(string tourId, string tourDateId, int seats);
        Task ReleaseQuotaAsync(string tourId, string tourDateId, int seats);

        Task RecalculateRatingAsync(string tourId);

        Task<long> CountAllAsync();
        Task<long> CountByStatusAsync(TourStatus status);

        // Aggregation: kategori bazında tur sayısı
        Task<Dictionary<string, int>> GetCategoryTourCountsAsync();
    }
}
