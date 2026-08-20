using Microsoft.AspNetCore.Mvc;
using Travel.Web.DTOs.TourDtos;
using Travel.Web.Helpers;
using Travel.Web.Models;
using Travel.Web.Services.CategoryServices;
using Travel.Web.Services.CommentServices;
using Travel.Web.Services.FavoriteServices;
using Travel.Web.Services.QuestionServices;
using Travel.Web.Services.TourServices;

namespace Travel.Web.Controllers
{
    public class ToursController : Controller
    {
        private readonly ITourService _tourService;
        private readonly ICategoryService _categoryService;
        private readonly ICommentService _commentService;
        private readonly IQuestionService _questionService;
        private readonly IFavoriteService _favoriteService;

        public ToursController(ITourService tourService, ICategoryService categoryService,
            ICommentService commentService, IQuestionService questionService, IFavoriteService favoriteService)
        {
            _tourService = tourService;
            _categoryService = categoryService;
            _commentService = commentService;
            _questionService = questionService;
            _favoriteService = favoriteService;
        }

        public async Task<IActionResult> Index(TourFilterDto filter)
        {
            var userId = User.GetUserId();
            var tours = await _tourService.GetCardsAsync(filter, userId);
            var categories = await _categoryService.GetAllAsync();

            var vm = new ToursListViewModel
            {
                Tours = tours,
                Filter = filter,
                Categories = categories.Select(c => new ResultCategoryDtoLite
                {
                    Id = c.Id,
                    Name = c.Name,
                    Count = c.TourCount
                }).ToList(),
                Countries = tours.Select(t => t.Country).Distinct().OrderBy(c => c).ToList()
            };
            ViewData["ActiveNav"] = "tours";
            return View(vm);
        }

        public async Task<IActionResult> Detail(string id)
        {
            var tour = await _tourService.GetDetailAsync(id);
            if (tour is null)
                return NotFound();

            var userId = User.GetUserId();
            var vm = new TourDetailViewModel
            {
                Tour = tour,
                Rating = await _commentService.GetRatingSummaryAsync(id),
                Comments = await _commentService.GetByTourAsync(id),
                Questions = await _questionService.GetByTourAsync(id, onlyAnswered: true),
                Similar = await _tourService.GetSimilarAsync(id, 3),
                IsFavorite = userId != null && await _favoriteService.IsFavoriteAsync(userId, id)
            };
            ViewData["ActiveNav"] = "tours";
            return View(vm);
        }
    }
}
