using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Travel.Web.DTOs.QuestionDtos;
using Travel.Web.Services.QuestionServices;

namespace Travel.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class QuestionController : Controller
    {
        private readonly IQuestionService _questionService;

        public QuestionController(IQuestionService questionService)
        {
            _questionService = questionService;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["ActiveNav"] = "questions";
            ViewData["Title"] = "Sorular";
            ViewData["PendingQuestions"] = await _questionService.CountUnansweredAsync();
            var list = await _questionService.GetUnansweredAsync();
            return View(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Answer(AnswerQuestionDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.AnswerText))
            {
                TempData["Error"] = "Cevap metni boş olamaz.";
                return RedirectToAction(nameof(Index));
            }

            await _questionService.AnswerAsync(dto);
            TempData["Success"] = "Soru yanıtlandı.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            await _questionService.DeleteAsync(id);
            TempData["Success"] = "Soru silindi.";
            return RedirectToAction(nameof(Index));
        }
    }
}
