using Travel.Web.Entities.Common;

namespace Travel.Web.Entities
{
    public class Category : BaseEntity
    {
        public LocalizedText Name { get; set; } = new();
        public string Slug { get; set; } = string.Empty;
    }
}
