using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Travel.Web.DTOs.DestinationDtos;
using Travel.Web.Services.DestinationServices;
using Travel.Web.Services.QuestionServices;

namespace Travel.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DestinationController : Controller
    {
        private readonly IDestinationService _destinationService;
        private readonly IQuestionService _questionService;

        public DestinationController(IDestinationService destinationService, IQuestionService questionService)
        {
            _destinationService = destinationService;
            _questionService = questionService;
        }

        private async Task LayoutAsync()
        {
            ViewData["ActiveNav"] = "destinations";
            ViewData["PendingQuestions"] = await _questionService.CountUnansweredAsync();
        }

        public async Task<IActionResult> Index()
        {
            await LayoutAsync();
            ViewData["Title"] = "Destinasyonlar";
            var list = await _destinationService.GetAllAsync();
            return View(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateDestinationDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.City) || string.IsNullOrWhiteSpace(dto.Country))
            {
                TempData["Error"] = "Şehir ve ülke gerekli.";
                return RedirectToAction(nameof(Index));
            }
            await _destinationService.CreateAsync(dto);
            TempData["Success"] = "Destinasyon eklendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(UpdateDestinationDto dto)
        {
            await _destinationService.UpdateAsync(dto);
            TempData["Success"] = "Destinasyon güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            await _destinationService.DeleteAsync(id);
            TempData["Success"] = "Destinasyon silindi.";
            return RedirectToAction(nameof(Index));
        }
    }
}
