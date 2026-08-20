using Travel.Web.DTOs.DestinationDtos;

namespace Travel.Web.Services.DestinationServices
{
    public interface IDestinationService
    {
        Task<List<ResultDestinationDto>> GetAllAsync();
        Task<ResultDestinationDto> GetByIdAsync(string id);
        Task CreateAsync(CreateDestinationDto dto);
        Task UpdateAsync(UpdateDestinationDto dto);
        Task DeleteAsync(string id);

        // Ana sayfa: popüler destinasyonlar
        Task<List<ResultDestinationDto>> GetPopularAsync(int take = 4);

        // Aggregation: destinasyon bazında rezervasyon sayısı
        Task<List<ResultDestinationDto>> GetReservationCountByDestinationAsync();
    }
}
