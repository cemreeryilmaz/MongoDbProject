namespace Travel.Web.DTOs.CategoryDtos
{
    public class CreateCategoryDto
    {
        public string? NameTr { get; set; }
        public string? NameEn { get; set; }
        public string? Slug { get; set; }
    }

    public class UpdateCategoryDto
    {
        public string? Id { get; set; }
        public string? NameTr { get; set; }
        public string? NameEn { get; set; }
        public string? Slug { get; set; }
    }

    public class ResultCategoryDto
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string NameTr { get; set; } = string.Empty;
        public string NameEn { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public int TourCount { get; set; }
    }
}
