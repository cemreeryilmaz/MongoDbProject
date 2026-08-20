using Travel.Web.DTOs.TourDtos;

namespace Travel.Web.Services.FavoriteServices
{
    public interface IFavoriteService
    {
        Task<bool> ToggleAsync(string userId, string tourId);
        Task<bool> IsFavoriteAsync(string userId, string tourId);
        Task<List<TourCardDto>> GetByUserAsync(string userId);
        Task<long> CountByUserAsync(string userId);
    }
}
