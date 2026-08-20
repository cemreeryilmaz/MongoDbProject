using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Travel.Web.DTOs.CommentDtos;
using Travel.Web.Helpers;
using Travel.Web.Services.CommentServices;

namespace Travel.Web.Controllers
{
    [Authorize]
    public class CommentController : Controller
    {
        private readonly ICommentService _commentService;

        public CommentController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateCommentDto dto)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Yorum en az 5 karakter olmalı ve 1-5 arası puan seçilmelidir.";
                return RedirectToAction("Detail", "Tours", new { id = dto.TourId });
            }

            await _commentService.CreateAsync(dto, User.GetUserId()!, User.GetFullName());
            TempData["Success"] = "Yorumun için teşekkürler!";
            return RedirectToAction("Detail", "Tours", new { id = dto.TourId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id, string tourId)
        {
            await _commentService.DeleteAsync(id);
            TempData["Success"] = "Yorum silindi.";
            return RedirectToAction("Index", "Profile", new { tab = "reviews" });
        }
    }
}
