using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Travel.Web.Entities;
using Travel.Web.Models;
using Travel.Web.Services.CommentServices;
using Travel.Web.Services.QuestionServices;
using Travel.Web.Services.ReservationServices;
using Travel.Web.Services.TourServices;
using Travel.Web.Services.UserServices;

namespace Travel.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly ITourService _tourService;
        private readonly IReservationService _reservationService;
        private readonly IUserService _userService;
        private readonly IQuestionService _questionService;
        private readonly ICommentService _commentService;

        public DashboardController(ITourService tourService, IReservationService reservationService,
            IUserService userService, IQuestionService questionService, ICommentService commentService)
        {
            _tourService = tourService;
            _reservationService = reservationService;
            _userService = userService;
            _questionService = questionService;
            _commentService = commentService;
        }

        public async Task<IActionResult> Index()
        {
            var mostReserved = await _reservationService.GetMostReservedTourAsync();
            var highestRevenue = await _reservationService.GetHighestRevenueTourAsync();
            var recentReservations = await _reservationService.GetFilteredAsync(new DTOs.ReservationDtos.ReservationFilterDto());

            var vm = new DashboardViewModel
            {
                PopularTours = await _tourService.GetPopularAsync(5),
                RecentReservations = recentReservations.Take(6).ToList(),
                RecentComments = await _commentService.GetRecentAsync(3),
                PendingQuestionList = (await _questionService.GetUnansweredAsync()).Take(4).ToList(),
                TotalTours = await _tourService.CountAllAsync(),
                ActiveTours = await _tourService.CountByStatusAsync(TourStatus.Active),
                PassiveTours = await _tourService.CountByStatusAsync(TourStatus.Passive),
                TotalReservations = await _reservationService.CountAllAsync(),
                MonthlyReservations = await _reservationService.CountThisMonthAsync(),
                TotalUsers = await _userService.CountAllAsync(),
                NewUsersThisMonth = await _userService.CountThisMonthAsync(),
                PendingQuestions = await _questionService.CountUnansweredAsync(),
                OverallRating = await _commentService.GetOverallAverageRatingAsync(),
                MonthlyChart = await _reservationService.GetMonthlyCountsAsync(6),
                MostReservedTour = mostReserved?.TourTitle,
                MostReservedCount = mostReserved?.Count ?? 0,
                HighestRevenueTour = highestRevenue?.TourTitle,
                HighestRevenue = highestRevenue?.Revenue ?? 0
            };

            ViewData["ActiveNav"] = "dashboard";
            ViewData["PendingQuestions"] = vm.PendingQuestions;
            ViewData["Title"] = "Dashboard";
            return View(vm);
        }
    }
}
