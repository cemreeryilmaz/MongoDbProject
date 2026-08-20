namespace Travel.Web.Entities.Common
{
    // Çok dilli içerik için MongoDB üzerinde saklanan gömülü (embedded) yapı.
    public class LocalizedText
    {
        public string Tr { get; set; } = string.Empty;
        public string En { get; set; } = string.Empty;

        public LocalizedText() { }

        public LocalizedText(string tr, string en)
        {
            Tr = tr;
            En = en;
        }

        public string Get(string culture)
        {
            var lang = (culture ?? "tr").Split('-')[0].ToLowerInvariant();
            return lang == "en" ? (string.IsNullOrWhiteSpace(En) ? Tr : En)
                                : (string.IsNullOrWhiteSpace(Tr) ? En : Tr);
        }
    }
}
