using Travel.Web.Entities.Common;

namespace Travel.Web.Entities
{
    public class Destination : BaseEntity
    {
        public string Country { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public LocalizedText Title { get; set; } = new();
        public string ImageUrl { get; set; } = string.Empty;
    }
}
