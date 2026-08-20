using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Travel.Web.DTOs.TourDtos;
using Travel.Web.Entities;
using Travel.Web.Services.CategoryServices;
using Travel.Web.Services.DestinationServices;
using Travel.Web.Services.QuestionServices;
using Travel.Web.Services.TourServices;

namespace Travel.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class TourController : Controller
    {
        private readonly ITourService _tourService;
        private readonly ICategoryService _categoryService;
        private readonly IDestinationService _destinationService;
        private readonly IQuestionService _questionService;

        public TourController(ITourService tourService, ICategoryService categoryService,
            IDestinationService destinationService, IQuestionService questionService)
        {
            _tourService = tourService;
            _categoryService = categoryService;
            _destinationService = destinationService;
            _questionService = questionService;
        }

        private async Task SetLayoutDataAsync()
        {
            ViewData["ActiveNav"] = "tours";
            ViewData["PendingQuestions"] = await _questionService.CountUnansweredAsync();
        }

        private async Task PopulateSelectListsAsync(string? categoryId = null, string? destinationId = null)
        {
            var categories = await _categoryService.GetAllAsync();
            var destinations = await _destinationService.GetAllAsync();
            ViewBag.Categories = categories.Select(c => new SelectListItem(c.Name, c.Id, c.Id == categoryId)).ToList();
            ViewBag.Destinations = destinations.Select(d => new SelectListItem($"{d.City} · {d.Country}", d.Id, d.Id == destinationId)).ToList();
        }

        public async Task<IActionResult> Index(TourFilterDto filter)
        {
            await SetLayoutDataAsync();
            ViewData["Title"] = "Tur Yönetimi";
            var rows = await _tourService.GetAdminRowsAsync(filter);
            ViewBag.Filter = filter;
            ViewBag.TotalTours = await _tourService.CountAllAsync();
            ViewBag.ActiveTours = await _tourService.CountByStatusAsync(TourStatus.Active);
            ViewBag.PassiveTours = await _tourService.CountByStatusAsync(TourStatus.Passive);
            return View(rows);
        }

        public async Task<IActionResult> Create()
        {
            await SetLayoutDataAsync();
            ViewData["Title"] = "Yeni Tur Ekle";
            await PopulateSelectListsAsync();
            return View(new CreateTourDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTourDto dto)
        {
            if (!ModelState.IsValid)
            {
                await SetLayoutDataAsync();
                await PopulateSelectListsAsync(dto.CategoryId, dto.DestinationId);
                return View(dto);
            }

            await _tourService.CreateAsync(dto);
            TempData["Success"] = "Tur başarıyla oluşturuldu.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(string id)
        {
            var dto = await _tourService.GetForUpdateAsync(id);
            if (dto is null)
                return NotFound();

            await SetLayoutDataAsync();
            ViewData["Title"] = "Tur Düzenle";
            await PopulateSelectListsAsync(dto.CategoryId, dto.DestinationId);
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(UpdateTourDto dto)
        {
            if (!ModelState.IsValid)
            {
                await SetLayoutDataAsync();
                await PopulateSelectListsAsync(dto.CategoryId, dto.DestinationId);
                return View(dto);
            }

            await _tourService.UpdateAsync(dto);
            TempData["Success"] = "Tur güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(string id)
        {
            await _tourService.ToggleStatusAsync(id);
            TempData["Success"] = "Tur durumu güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            await _tourService.DeleteAsync(id);
            TempData["Success"] = "Tur silindi.";
            return RedirectToAction(nameof(Index));
        }
    }
}
