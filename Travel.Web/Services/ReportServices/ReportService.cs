using System.Globalization;
using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Travel.Web.Entities;
using Travel.Web.Services.ReservationServices;
using Travel.Web.Services.TourServices;

namespace Travel.Web.Services.ReportServices
{
    public class ReportService : IReportService
    {
        private readonly IReservationService _reservationService;
        private readonly ITourService _tourService;
        private static readonly CultureInfo Tr = new("tr-TR");

        public ReportService(IReservationService reservationService, ITourService tourService)
        {
            _reservationService = reservationService;
            _tourService = tourService;
        }

        private static readonly string[] Headers =
        {
            "Ad Soyad", "E-posta", "Telefon", "Tur", "Tur Tarihi",
            "Yetişkin", "Çocuk", "Toplam Kişi", "Rezervasyon Tarihi", "Toplam Ücret", "Durum"
        };

        private static string StatusText(ReservationStatus s) => s switch
        {
            ReservationStatus.Confirmed => "Onaylandı",
            ReservationStatus.Cancelled => "İptal Edildi",
            _ => "Bekliyor"
        };

        public async Task<(byte[] Content, string FileName)> GenerateExcelAsync(string tourId, string? tourDateId = null)
        {
            var (tourTitle, participants) = await GetDataAsync(tourId, tourDateId);

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Katilimcilar");

            ws.Cell(1, 1).Value = $"Tur Katılımcı Raporu — {tourTitle}";
            ws.Range(1, 1, 1, Headers.Length).Merge();
            ws.Cell(1, 1).Style.Font.Bold = true;
            ws.Cell(1, 1).Style.Font.FontSize = 14;

            for (int i = 0; i < Headers.Length; i++)
            {
                var cell = ws.Cell(3, i + 1);
                cell.Value = Headers[i];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#0e2a3b");
                cell.Style.Font.FontColor = XLColor.White;
            }

            int row = 4;
            foreach (var r in participants)
            {
                ws.Cell(row, 1).Value = r.FullName;
                ws.Cell(row, 2).Value = r.Email;
                ws.Cell(row, 3).Value = r.Phone;
                ws.Cell(row, 4).Value = r.TourTitle;
                ws.Cell(row, 5).Value = $"{r.StartDate:dd.MM.yyyy} - {r.EndDate:dd.MM.yyyy}";
                ws.Cell(row, 6).Value = r.AdultCount;
                ws.Cell(row, 7).Value = r.ChildCount;
                ws.Cell(row, 8).Value = r.TotalGuests;
                ws.Cell(row, 9).Value = r.CreatedDate.ToString("dd.MM.yyyy");
                ws.Cell(row, 10).Value = r.TotalPrice;
                ws.Cell(row, 10).Style.NumberFormat.Format = "#,##0.00 ₺";
                ws.Cell(row, 11).Value = StatusText(r.Status);
                row++;
            }

            ws.Columns().AdjustToContents();
            using var ms = new MemoryStream();
            workbook.SaveAs(ms);
            var fileName = $"Katilimci-Raporu-{DateTime.Now:yyyyMMdd-HHmm}.xlsx";
            return (ms.ToArray(), fileName);
        }

        public async Task<(byte[] Content, string FileName)> GeneratePdfAsync(string tourId, string? tourDateId = null)
        {
            var (tourTitle, participants) = await GetDataAsync(tourId, tourDateId);

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(28);
                    page.DefaultTextStyle(x => x.FontSize(9));

                    page.Header().Column(col =>
                    {
                        col.Item().Text("Travelio — Tur Katılımcı Raporu")
                            .FontSize(16).Bold().FontColor("#0e2a3b");
                        col.Item().Text(tourTitle).FontSize(11).FontColor("#0b7f80");
                        col.Item().Text($"Oluşturulma: {DateTime.Now:dd.MM.yyyy HH:mm}").FontSize(8).FontColor(Colors.Grey.Medium);
                    });

                    page.Content().PaddingTop(10).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(2);   // Ad Soyad
                            columns.RelativeColumn(2.5f); // E-posta
                            columns.RelativeColumn(1.5f); // Telefon
                            columns.RelativeColumn(2);   // Tur
                            columns.RelativeColumn(2);   // Tarih
                            columns.RelativeColumn(0.8f); // Yetişkin
                            columns.RelativeColumn(0.8f); // Çocuk
                            columns.RelativeColumn(0.8f); // Toplam
                            columns.RelativeColumn(1.4f); // Rez. Tarihi
                            columns.RelativeColumn(1.4f); // Ücret
                            columns.RelativeColumn(1.2f); // Durum
                        });

                        table.Header(header =>
                        {
                            foreach (var h in Headers)
                                header.Cell().Background("#0e2a3b").Padding(4)
                                    .Text(h).FontColor(Colors.White).Bold().FontSize(8);
                        });

                        foreach (var r in participants)
                        {
                            void C(string text) => table.Cell().BorderBottom(0.5f)
                                .BorderColor("#e7e2d8").Padding(4).Text(text).FontSize(8);

                            C(r.FullName);
                            C(r.Email);
                            C(r.Phone);
                            C(r.TourTitle);
                            C($"{r.StartDate:dd.MM.yyyy} - {r.EndDate:dd.MM.yyyy}");
                            C(r.AdultCount.ToString());
                            C(r.ChildCount.ToString());
                            C(r.TotalGuests.ToString());
                            C(r.CreatedDate.ToString("dd.MM.yyyy"));
                            C(r.TotalPrice.ToString("#,##0", Tr) + " ₺");
                            C(StatusText(r.Status));
                        }
                    });

                    page.Footer().AlignRight().Text(x =>
                    {
                        x.Span("Toplam katılımcı: ").FontSize(8);
                        x.Span(participants.Count.ToString()).Bold().FontSize(8);
                    });
                });
            });

            var bytes = document.GeneratePdf();
            var fileName = $"Katilimci-Raporu-{DateTime.Now:yyyyMMdd-HHmm}.pdf";
            return (bytes, fileName);
        }

        private async Task<(string TourTitle, List<Reservation> Participants)> GetDataAsync(string tourId, string? tourDateId)
        {
            var tour = await _tourService.GetEntityAsync(tourId);
            var title = tour?.Title.Tr ?? "Tur";
            var participants = await _reservationService.GetParticipantsAsync(tourId, tourDateId);
            return (title, participants);
        }
    }
}
