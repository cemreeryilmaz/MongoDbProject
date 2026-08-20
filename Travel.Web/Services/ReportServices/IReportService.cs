namespace Travel.Web.Services.ReportServices
{
    public interface IReportService
    {
        // Tur katılımcı raporu — MemoryStream üzerinden doğrudan indirilir
        Task<(byte[] Content, string FileName)> GenerateExcelAsync(string tourId, string? tourDateId = null);
        Task<(byte[] Content, string FileName)> GeneratePdfAsync(string tourId, string? tourDateId = null);
    }
}
