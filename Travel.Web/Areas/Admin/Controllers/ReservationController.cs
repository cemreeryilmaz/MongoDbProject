using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Travel.Web.DTOs.ReservationDtos;
using Travel.Web.Entities;
using Travel.Web.Services.QuestionServices;
using Travel.Web.Services.ReservationServices;
using Travel.Web.Services.TourServices;
using Travel.Web.DTOs.TourDtos;

namespace Travel.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ReservationController : Controller
    {
        private readonly IReservationService _reservationService;
        private readonly IQuestionService _questionService;
        private readonly ITourService _tourService;

        public ReservationController(IReservationService reservationService, IQuestionService questionService, ITourService tourService)
        {
            _reservationService = reservationService;
            _questionService = questionService;
            _tourService = tourService;
        }

        public async Task<IActionResult> Index(ReservationFilterDto filter)
        {
            ViewData["ActiveNav"] = "reservations";
            ViewData["Title"] = "Rezervasyonlar";
            ViewData["PendingQuestions"] = await _questionService.CountUnansweredAsync();
            ViewBag.Filter = filter;
            ViewBag.Tours = await _tourService.GetAdminRowsAsync(new TourFilterDto());
            var list = await _reservationService.GetFilteredAsync(filter);
            return View(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetStatus(string id, ReservationStatus status)
        {
            await _reservationService.SetStatusAsync(id, status);
            TempData["Success"] = "Rezervasyon durumu güncellendi.";
            return RedirectToAction(nameof(Index));
        }
    }
}
