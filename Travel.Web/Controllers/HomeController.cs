using System.Diagnostics;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Travel.Web.Helpers;
using Travel.Web.Models;
using Travel.Web.Services.CommentServices;
using Travel.Web.Services.DestinationServices;
using Travel.Web.Services.TourServices;

namespace Travel.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ITourService _tourService;
        private readonly IDestinationService _destinationService;
        private readonly ICommentService _commentService;

        public HomeController(ITourService tourService, IDestinationService destinationService, ICommentService commentService)
        {
            _tourService = tourService;
            _destinationService = destinationService;
            _commentService = commentService;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.GetUserId();
            var vm = new HomeViewModel
            {
                PopularTours = await _tourService.GetPopularAsync(6, userId),
                Destinations = await _destinationService.GetPopularAsync(4),
                RecentComments = await _commentService.GetRecentAsync(3)
            };
            ViewData["ActiveNav"] = "home";
            return View(vm);
        }

        [HttpGet]
        public IActionResult SetLanguage(string culture, string? returnUrl = null)
        {
            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1) });

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);
            return RedirectToAction("Index");
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
