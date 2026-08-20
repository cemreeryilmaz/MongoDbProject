using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Travel.Web.DTOs.CategoryDtos;
using Travel.Web.Services.CategoryServices;
using Travel.Web.Services.QuestionServices;

namespace Travel.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;
        private readonly IQuestionService _questionService;

        public CategoryController(ICategoryService categoryService, IQuestionService questionService)
        {
            _categoryService = categoryService;
            _questionService = questionService;
        }

        private async Task LayoutAsync()
        {
            ViewData["ActiveNav"] = "categories";
            ViewData["PendingQuestions"] = await _questionService.CountUnansweredAsync();
        }

        public async Task<IActionResult> Index()
        {
            await LayoutAsync();
            ViewData["Title"] = "Kategoriler";
            var list = await _categoryService.GetAllAsync();
            return View(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateCategoryDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.NameTr))
            {
                TempData["Error"] = "Kategori adı gerekli.";
                return RedirectToAction(nameof(Index));
            }
            await _categoryService.CreateAsync(dto);
            TempData["Success"] = "Kategori eklendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(UpdateCategoryDto dto)
        {
            await _categoryService.UpdateAsync(dto);
            TempData["Success"] = "Kategori güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            await _categoryService.DeleteAsync(id);
            TempData["Success"] = "Kategori silindi.";
            return RedirectToAction(nameof(Index));
        }
    }
}
