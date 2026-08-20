using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Travel.Web.DTOs.ReservationDtos;
using Travel.Web.Helpers;
using Travel.Web.Services.ReservationServices;

namespace Travel.Web.Controllers
{
    [Authorize]
    public class ReservationController : Controller
    {
        private readonly IReservationService _reservationService;

        public ReservationController(IReservationService reservationService)
        {
            _reservationService = reservationService;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateReservationDto dto)
        {
            var userId = User.GetUserId()!;

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Rezervasyon bilgileri eksik veya hatalı.";
                return RedirectToAction("Detail", "Tours", new { id = dto.TourId });
            }

            var (success, message) = await _reservationService.CreateAsync(dto, userId);
            if (success)
                TempData["Success"] = message;
            else
                TempData["Error"] = message;

            return RedirectToAction("Index", "Profile", new { tab = "trips" });
        }
    }
}
