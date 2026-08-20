using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Travel.Web.DTOs.UserDtos;
using Travel.Web.Helpers;
using Travel.Web.Models;
using Travel.Web.Services.CommentServices;
using Travel.Web.Services.FavoriteServices;
using Travel.Web.Services.QuestionServices;
using Travel.Web.Services.ReservationServices;
using Travel.Web.Services.UserServices;

namespace Travel.Web.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly IUserService _userService;
        private readonly IReservationService _reservationService;
        private readonly IFavoriteService _favoriteService;
        private readonly ICommentService _commentService;
        private readonly IQuestionService _questionService;

        public ProfileController(IUserService userService, IReservationService reservationService,
            IFavoriteService favoriteService, ICommentService commentService, IQuestionService questionService)
        {
            _userService = userService;
            _reservationService = reservationService;
            _favoriteService = favoriteService;
            _commentService = commentService;
            _questionService = questionService;
        }

        public async Task<IActionResult> Index(string tab = "overview")
        {
            var userId = User.GetUserId()!;
            var profile = await _userService.GetProfileAsync(userId);
            if (profile is null)
                return RedirectToAction("Logout", "Account");

            var vm = new ProfileViewModel
            {
                User = profile,
                Reservations = await _reservationService.GetByUserAsync(userId),
                Favorites = await _favoriteService.GetByUserAsync(userId),
                Comments = await _commentService.GetByUserAsync(userId),
                Questions = await _questionService.GetByUserAsync(userId)
            };
            ViewData["ActiveNav"] = "profile";
            ViewData["Tab"] = tab;
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(UpdateProfileDto dto)
        {
            dto.Id = User.GetUserId();
            await _userService.UpdateProfileAsync(dto);
            TempData["Success"] = "Profil bilgilerin güncellendi.";
            return RedirectToAction("Index", new { tab = "profile" });
        }
    }
}
