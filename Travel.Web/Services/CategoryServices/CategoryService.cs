using MongoDB.Driver;
using Travel.Web.Context;
using Travel.Web.DTOs.CategoryDtos;
using Travel.Web.Entities;
using Travel.Web.Entities.Common;
using Travel.Web.Helpers;

namespace Travel.Web.Services.CategoryServices
{
    public class CategoryService : ICategoryService
    {
        private readonly MongoDbContext _context;

        public CategoryService(MongoDbContext context)
        {
            _context = context;
        }

        public async Task<List<ResultCategoryDto>> GetAllAsync()
        {
            var categories = await _context.Categories.Find(_ => true).ToListAsync();
            var lang = CultureHelper.CurrentLang;

            var result = new List<ResultCategoryDto>();
            foreach (var c in categories)
            {
                var count = (int)await _context.Tours.CountDocumentsAsync(t => t.CategoryId == c.Id);
                result.Add(new ResultCategoryDto
                {
                    Id = c.Id,
                    Name = c.Name.Get(lang),
                    NameTr = c.Name.Tr,
                    NameEn = c.Name.En,
                    Slug = c.Slug,
                    TourCount = count
                });
            }
            return result;
        }

        public async Task<ResultCategoryDto> GetByIdAsync(string id)
        {
            var c = await _context.Categories.Find(x => x.Id == id).FirstOrDefaultAsync();
            if (c == null) return new ResultCategoryDto();
            var lang = CultureHelper.CurrentLang;
            return new ResultCategoryDto
            {
                Id = c.Id,
                Name = c.Name.Get(lang),
                NameTr = c.Name.Tr,
                NameEn = c.Name.En,
                Slug = c.Slug
            };
        }

        public async Task CreateAsync(CreateCategoryDto dto)
        {
            var category = new Category
            {
                Name = new LocalizedText(dto.NameTr ?? string.Empty, dto.NameEn ?? string.Empty),
                Slug = dto.Slug ?? Slugify(dto.NameTr)
            };
            await _context.Categories.InsertOneAsync(category);
        }

        public async Task UpdateAsync(UpdateCategoryDto dto)
        {
            var update = Builders<Category>.Update
                .Set(x => x.Name, new LocalizedText(dto.NameTr ?? string.Empty, dto.NameEn ?? string.Empty))
                .Set(x => x.Slug, dto.Slug ?? Slugify(dto.NameTr));
            await _context.Categories.UpdateOneAsync(x => x.Id == dto.Id, update);
        }

        public async Task DeleteAsync(string id)
        {
            await _context.Categories.DeleteOneAsync(x => x.Id == id);
        }

        private static string Slugify(string? text)
        {
            if (string.IsNullOrWhiteSpace(text)) return string.Empty;
            return text.Trim().ToLowerInvariant()
                .Replace("ı", "i").Replace("ş", "s").Replace("ğ", "g")
                .Replace("ü", "u").Replace("ö", "o").Replace("ç", "c")
                .Replace(" ", "-").Replace("&", "ve");
        }
    }
}
