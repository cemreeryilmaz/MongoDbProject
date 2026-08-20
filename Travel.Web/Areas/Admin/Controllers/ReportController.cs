using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Travel.Web.Services.ReportServices;

namespace Travel.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ReportController : Controller
    {
        private readonly IReportService _reportService;

        public ReportController(IReportService reportService)
        {
            _reportService = reportService;
        }

        [HttpGet]
        public async Task<IActionResult> Excel(string tourId, string? tourDateId = null)
        {
            if (string.IsNullOrEmpty(tourId))
                return BadRequest("Tur seçilmelidir.");

            var (content, fileName) = await _reportService.GenerateExcelAsync(tourId, tourDateId);
            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        [HttpGet]
        public async Task<IActionResult> Pdf(string tourId, string? tourDateId = null)
        {
            if (string.IsNullOrEmpty(tourId))
                return BadRequest("Tur seçilmelidir.");

            var (content, fileName) = await _reportService.GeneratePdfAsync(tourId, tourDateId);
            return File(content, "application/pdf", fileName);
        }
    }
}
