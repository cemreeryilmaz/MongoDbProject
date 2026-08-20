using MongoDB.Bson;
using MongoDB.Driver;
using Travel.Web.Context;
using Travel.Web.DTOs.DestinationDtos;
using Travel.Web.Entities;
using Travel.Web.Entities.Common;
using Travel.Web.Helpers;

namespace Travel.Web.Services.DestinationServices
{
    public class DestinationService : IDestinationService
    {
        private readonly MongoDbContext _context;

        public DestinationService(MongoDbContext context)
        {
            _context = context;
        }

        public async Task<List<ResultDestinationDto>> GetAllAsync()
        {
            var list = await _context.Destinations.Find(_ => true).ToListAsync();
            var lang = CultureHelper.CurrentLang;
            var result = new List<ResultDestinationDto>();
            foreach (var d in list)
            {
                var count = (int)await _context.Tours.CountDocumentsAsync(t => t.Country == d.Country);
                result.Add(Map(d, lang, count));
            }
            return result;
        }

        public async Task<ResultDestinationDto> GetByIdAsync(string id)
        {
            var d = await _context.Destinations.Find(x => x.Id == id).FirstOrDefaultAsync();
            return d == null ? new ResultDestinationDto() : Map(d, CultureHelper.CurrentLang, 0);
        }

        public async Task CreateAsync(CreateDestinationDto dto)
        {
            var destination = new Destination
            {
                Country = dto.Country ?? string.Empty,
                City = dto.City ?? string.Empty,
                Title = new LocalizedText(dto.TitleTr ?? string.Empty, dto.TitleEn ?? string.Empty),
                ImageUrl = dto.ImageUrl ?? string.Empty
            };
            await _context.Destinations.InsertOneAsync(destination);
        }

        public async Task UpdateAsync(UpdateDestinationDto dto)
        {
            var update = Builders<Destination>.Update
                .Set(x => x.Country, dto.Country ?? string.Empty)
                .Set(x => x.City, dto.City ?? string.Empty)
                .Set(x => x.Title, new LocalizedText(dto.TitleTr ?? string.Empty, dto.TitleEn ?? string.Empty))
                .Set(x => x.ImageUrl, dto.ImageUrl ?? string.Empty);
            await _context.Destinations.UpdateOneAsync(x => x.Id == dto.Id, update);
        }

        public async Task DeleteAsync(string id)
        {
            await _context.Destinations.DeleteOneAsync(x => x.Id == id);
        }

        public async Task<List<ResultDestinationDto>> GetPopularAsync(int take = 4)
        {
            var withCounts = await GetReservationCountByDestinationAsync();
            return withCounts.Take(take).ToList();
        }

        // MongoDB Aggregation Pipeline: destinasyon (ülke) bazında rezervasyon sayısı
        public async Task<List<ResultDestinationDto>> GetReservationCountByDestinationAsync()
        {
            var pipeline = new[]
            {
                new BsonDocument("$group", new BsonDocument
                {
                    { "_id", "$Country" },
                    { "count", new BsonDocument("$sum", 1) }
                })
            };

            var grouped = await _context.Reservations
                .Aggregate<BsonDocument>(pipeline)
                .ToListAsync();

            var countByCountry = grouped.ToDictionary(
                g => g["_id"].IsBsonNull ? string.Empty : g["_id"].AsString,
                g => g["count"].ToInt32());

            var destinations = await _context.Destinations.Find(_ => true).ToListAsync();
            var lang = CultureHelper.CurrentLang;

            return destinations
                .Select(d =>
                {
                    var dto = Map(d, lang, 0);
                    dto.ReservationCount = countByCountry.GetValueOrDefault(d.Country, 0);
                    return dto;
                })
                .OrderByDescending(d => d.ReservationCount)
                .ToList();
        }

        private static ResultDestinationDto Map(Destination d, string lang, int tourCount) => new()
        {
            Id = d.Id,
            Country = d.Country,
            City = d.City,
            Title = string.IsNullOrWhiteSpace(d.Title.Get(lang)) ? d.City : d.Title.Get(lang),
            ImageUrl = d.ImageUrl,
            TourCount = tourCount
        };
    }
}
