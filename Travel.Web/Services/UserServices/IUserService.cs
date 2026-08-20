using Travel.Web.DTOs.UserDtos;
using Travel.Web.Entities;

namespace Travel.Web.Services.UserServices
{
    public interface IUserService
    {
        Task<(bool Success, string Message, User? User)> RegisterAsync(RegisterDto dto);
        Task<User?> ValidateCredentialsAsync(string email, string password);
        Task<User?> GetByIdAsync(string id);
        Task<ResultUserDto?> GetProfileAsync(string id);
        Task UpdateProfileAsync(UpdateProfileDto dto);
        Task<long> CountAllAsync();
        Task<long> CountThisMonthAsync();
    }
}
