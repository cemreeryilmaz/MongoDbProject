using MongoDB.Driver;
using Travel.Web.Context;
using Travel.Web.DTOs.UserDtos;
using Travel.Web.Entities;
using Travel.Web.Helpers;

namespace Travel.Web.Services.UserServices
{
    public class UserService : IUserService
    {
        private readonly MongoDbContext _context;

        public UserService(MongoDbContext context)
        {
            _context = context;
        }

        public async Task<(bool Success, string Message, User? User)> RegisterAsync(RegisterDto dto)
        {
            var email = (dto.Email ?? string.Empty).Trim().ToLowerInvariant();
            var exists = await _context.Users.Find(x => x.Email == email).AnyAsync();
            if (exists)
                return (false, "Bu e-posta adresi zaten kayıtlı.", null);

            var user = new User
            {
                FirstName = dto.FirstName?.Trim() ?? string.Empty,
                LastName = dto.LastName?.Trim() ?? string.Empty,
                Email = email,
                Phone = dto.Phone?.Trim() ?? string.Empty,
                PasswordHash = PasswordHasher.Hash(dto.Password ?? string.Empty),
                Role = UserRole.Customer,
                CreatedDate = DateTime.UtcNow
            };
            await _context.Users.InsertOneAsync(user);
            return (true, "Hesabınız başarıyla oluşturuldu.", user);
        }

        public async Task<User?> ValidateCredentialsAsync(string email, string password)
        {
            var mail = (email ?? string.Empty).Trim().ToLowerInvariant();
            var user = await _context.Users.Find(x => x.Email == mail).FirstOrDefaultAsync();
            if (user == null) return null;
            return PasswordHasher.Verify(password ?? string.Empty, user.PasswordHash) ? user : null;
        }

        public async Task<User?> GetByIdAsync(string id) =>
            await _context.Users.Find(x => x.Id == id).FirstOrDefaultAsync();

        public async Task<ResultUserDto?> GetProfileAsync(string id)
        {
            var u = await GetByIdAsync(id);
            if (u == null) return null;
            return new ResultUserDto
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                FullName = u.FullName,
                Email = u.Email,
                Phone = u.Phone,
                City = u.City,
                Country = u.Country,
                BirthDate = u.BirthDate,
                Role = u.Role.ToString()
            };
        }

        public async Task UpdateProfileAsync(UpdateProfileDto dto)
        {
            var update = Builders<User>.Update
                .Set(x => x.FirstName, dto.FirstName ?? string.Empty)
                .Set(x => x.LastName, dto.LastName ?? string.Empty)
                .Set(x => x.Phone, dto.Phone ?? string.Empty)
                .Set(x => x.City, dto.City ?? string.Empty)
                .Set(x => x.Country, dto.Country ?? string.Empty)
                .Set(x => x.BirthDate, dto.BirthDate);
            await _context.Users.UpdateOneAsync(x => x.Id == dto.Id, update);
        }

        public async Task<long> CountAllAsync() =>
            await _context.Users.CountDocumentsAsync(_ => true);

        public async Task<long> CountThisMonthAsync()
        {
            var start = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
            return await _context.Users.CountDocumentsAsync(x => x.CreatedDate >= start);
        }
    }
}
