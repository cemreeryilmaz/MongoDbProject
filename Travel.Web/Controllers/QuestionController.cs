using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Travel.Web.DTOs.QuestionDtos;
using Travel.Web.Helpers;
using Travel.Web.Services.QuestionServices;

namespace Travel.Web.Controllers
{
    [Authorize]
    public class QuestionController : Controller
    {
        private readonly IQuestionService _questionService;

        public QuestionController(IQuestionService questionService)
        {
            _questionService = questionService;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ask(CreateQuestionDto dto)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Soru en az 5 karakter olmalıdır.";
                return RedirectToAction("Detail", "Tours", new { id = dto.TourId });
            }

            await _questionService.CreateAsync(dto, User.GetUserId()!, User.GetFullName());
            TempData["Success"] = "Sorun alındı! Ekibimiz en kısa sürede yanıtlayacak.";
            return RedirectToAction("Detail", "Tours", new { id = dto.TourId });
        }
    }
}
