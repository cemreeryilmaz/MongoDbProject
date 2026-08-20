using System.Globalization;
using MongoDB.Bson;
using MongoDB.Driver;
using Travel.Web.Context;
using Travel.Web.DTOs.ReservationDtos;
using Travel.Web.Entities;
using Travel.Web.Helpers;
using Travel.Web.Services.TourServices;
using Travel.Web.Services.UserServices;

namespace Travel.Web.Services.ReservationServices
{
    public class ReservationService : IReservationService
    {
        private readonly MongoDbContext _context;
        private readonly ITourService _tourService;
        private readonly IUserService _userService;

        public ReservationService(MongoDbContext context, ITourService tourService, IUserService userService)
        {
            _context = context;
            _tourService = tourService;
            _userService = userService;
        }

        public async Task<(bool Success, string Message)> CreateAsync(CreateReservationDto dto, string userId)
        {
            var tour = await _tourService.GetEntityAsync(dto.TourId ?? string.Empty);
            if (tour == null) return (false, "Tur bulunamadı.");

            var date = tour.Dates.FirstOrDefault(d => d.Id == dto.TourDateId);
            if (date == null) return (false, "Lütfen geçerli bir tur tarihi seçin.");

            var seats = Math.Max(1, dto.AdultCount) + Math.Max(0, dto.ChildCount);
            if (date.RemainingQuota <= 0)
                return (false, "Seçtiğiniz tarih için kontenjan dolmuştur.");
            if (seats > date.RemainingQuota)
                return (false, $"Bu tarih için yalnızca {date.RemainingQuota} kişilik kontenjan kalmıştır.");

            var reserved = await _tourService.TryReserveQuotaAsync(tour.Id, date.Id, seats);
            if (!reserved) return (false, "Kontenjan güncellenemedi, lütfen tekrar deneyin.");

            var user = await _userService.GetByIdAsync(userId);
            var lang = CultureHelper.CurrentLang;

            var childPrice = Math.Round(tour.Price * 0.6m);
            var total = dto.AdultCount * tour.Price + dto.ChildCount * childPrice;

            var reservation = new Reservation
            {
                ReservationNo = "TRV-" + DateTime.UtcNow.Ticks.ToString().Substring(10),
                TourId = tour.Id,
                TourTitle = tour.Title.Get(lang),
                TourImage = tour.CoverImage,
                Country = tour.Country,
                UserId = userId,
                FullName = string.IsNullOrWhiteSpace(dto.FullName) ? user?.FullName ?? "" : dto.FullName!,
                Email = string.IsNullOrWhiteSpace(dto.Email) ? user?.Email ?? "" : dto.Email!,
                Phone = string.IsNullOrWhiteSpace(dto.Phone) ? user?.Phone ?? "" : dto.Phone!,
                TourDateId = date.Id,
                StartDate = date.StartDate,
                EndDate = date.EndDate,
                AdultCount = dto.AdultCount,
                ChildCount = dto.ChildCount,
                TotalPrice = total,
                Status = ReservationStatus.Pending,
                CreatedDate = DateTime.UtcNow
            };
            await _context.Reservations.InsertOneAsync(reservation);
            return (true, $"Rezervasyonunuz alındı. Rezervasyon No: {reservation.ReservationNo}");
        }

        public async Task<List<ResultReservationDto>> GetByUserAsync(string userId)
        {
            var list = await _context.Reservations
                .Find(x => x.UserId == userId)
                .SortByDescending(x => x.CreatedDate)
                .ToListAsync();
            return list.Select(Map).ToList();
        }

        public async Task<List<ResultReservationDto>> GetFilteredAsync(ReservationFilterDto filter)
        {
            var builder = Builders<Reservation>.Filter;
            var f = builder.Empty;
            if (!string.IsNullOrWhiteSpace(filter.TourId))
                f &= builder.Eq(x => x.TourId, filter.TourId);
            if (!string.IsNullOrWhiteSpace(filter.UserId))
                f &= builder.Eq(x => x.UserId, filter.UserId);
            if (filter.Status.HasValue)
                f &= builder.Eq(x => x.Status, filter.Status.Value);
            if (filter.Date.HasValue)
                f &= builder.Gte(x => x.StartDate, filter.Date.Value.Date);

            var list = await _context.Reservations.Find(f).SortByDescending(x => x.CreatedDate).ToListAsync();
            return list.Select(Map).ToList();
        }

        public async Task<ResultReservationDto?> GetByIdAsync(string id)
        {
            var r = await _context.Reservations.Find(x => x.Id == id).FirstOrDefaultAsync();
            return r == null ? null : Map(r);
        }

        public async Task SetStatusAsync(string id, ReservationStatus status)
        {
            var res = await _context.Reservations.Find(x => x.Id == id).FirstOrDefaultAsync();
            if (res == null) return;

            // İptal edilirse kontenjan iade edilir
            if (status == ReservationStatus.Cancelled && res.Status != ReservationStatus.Cancelled)
                await _tourService.ReleaseQuotaAsync(res.TourId, res.TourDateId, res.TotalGuests);

            await _context.Reservations.UpdateOneAsync(x => x.Id == id,
                Builders<Reservation>.Update.Set(x => x.Status, status));
        }

        public async Task<List<Reservation>> GetParticipantsAsync(string tourId, string? tourDateId = null)
        {
            var builder = Builders<Reservation>.Filter;
            var f = builder.Eq(x => x.TourId, tourId);
            if (!string.IsNullOrWhiteSpace(tourDateId))
                f &= builder.Eq(x => x.TourDateId, tourDateId);
            return await _context.Reservations.Find(f).SortBy(x => x.CreatedDate).ToListAsync();
        }

        public async Task<long> CountAllAsync() =>
            await _context.Reservations.CountDocumentsAsync(_ => true);

        public async Task<long> CountThisMonthAsync()
        {
            var start = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
            return await _context.Reservations.CountDocumentsAsync(x => x.CreatedDate >= start);
        }

        // Aggregation Pipeline: son N aylık rezervasyon sayıları
        public async Task<List<MonthlyReservationDto>> GetMonthlyCountsAsync(int months = 6)
        {
            var since = DateTime.UtcNow.AddMonths(-(months - 1));
            since = new DateTime(since.Year, since.Month, 1);

            var pipeline = new[]
            {
                new BsonDocument("$match", new BsonDocument("CreatedDate",
                    new BsonDocument("$gte", since))),
                new BsonDocument("$group", new BsonDocument
                {
                    { "_id", new BsonDocument
                        {
                            { "y", new BsonDocument("$year", "$CreatedDate") },
                            { "m", new BsonDocument("$month", "$CreatedDate") }
                        }
                    },
                    { "count", new BsonDocument("$sum", 1) }
                })
            };

            var grouped = await _context.Reservations.Aggregate<BsonDocument>(pipeline).ToListAsync();
            var map = grouped.ToDictionary(
                g => (g["_id"]["y"].ToInt32(), g["_id"]["m"].ToInt32()),
                g => g["count"].ToInt32());

            var trCulture = new CultureInfo("tr-TR");
            var result = new List<MonthlyReservationDto>();
            for (int i = 0; i < months; i++)
            {
                var d = since.AddMonths(i);
                result.Add(new MonthlyReservationDto
                {
                    Year = d.Year,
                    Month = d.Month,
                    Label = d.ToString("MMMM", trCulture),
                    Count = map.GetValueOrDefault((d.Year, d.Month), 0)
                });
            }
            return result;
        }

        // Aggregation Pipeline: en yüksek gelir sağlayan tur
        public async Task<(string TourTitle, decimal Revenue)?> GetHighestRevenueTourAsync()
        {
            var pipeline = new[]
            {
                new BsonDocument("$group", new BsonDocument
                {
                    { "_id", "$TourTitle" },
                    { "revenue", new BsonDocument("$sum", "$TotalPrice") }
                }),
                new BsonDocument("$sort", new BsonDocument("revenue", -1)),
                new BsonDocument("$limit", 1)
            };
            var top = await _context.Reservations.Aggregate<BsonDocument>(pipeline).FirstOrDefaultAsync();
            if (top == null) return null;
            return (top["_id"].IsBsonNull ? "-" : top["_id"].AsString, top["revenue"].ToDecimal());
        }

        // Aggregation Pipeline: en çok rezervasyon alan tur
        public async Task<(string TourTitle, int Count)?> GetMostReservedTourAsync()
        {
            var pipeline = new[]
            {
                new BsonDocument("$group", new BsonDocument
                {
                    { "_id", "$TourTitle" },
                    { "count", new BsonDocument("$sum", 1) }
                }),
                new BsonDocument("$sort", new BsonDocument("count", -1)),
                new BsonDocument("$limit", 1)
            };
            var top = await _context.Reservations.Aggregate<BsonDocument>(pipeline).FirstOrDefaultAsync();
            if (top == null) return null;
            return (top["_id"].IsBsonNull ? "-" : top["_id"].AsString, top["count"].ToInt32());
        }

        private static ResultReservationDto Map(Reservation r) => new()
        {
            Id = r.Id,
            ReservationNo = r.ReservationNo,
            TourId = r.TourId,
            TourTitle = r.TourTitle,
            TourImage = r.TourImage,
            Country = r.Country,
            UserId = r.UserId,
            FullName = r.FullName,
            Email = r.Email,
            Phone = r.Phone,
            StartDate = r.StartDate,
            EndDate = r.EndDate,
            AdultCount = r.AdultCount,
            ChildCount = r.ChildCount,
            TotalGuests = r.TotalGuests,
            TotalPrice = r.TotalPrice,
            Status = r.Status,
            CreatedDate = r.CreatedDate
        };
    }
}
