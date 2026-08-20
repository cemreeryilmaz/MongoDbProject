using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Travel.Web.Helpers;
using Travel.Web.Services.FavoriteServices;

namespace Travel.Web.Controllers
{
    [Authorize]
    public class FavoriteController : Controller
    {
        private readonly IFavoriteService _favoriteService;

        public FavoriteController(IFavoriteService favoriteService)
        {
            _favoriteService = favoriteService;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Toggle(string tourId, string? returnUrl = null)
        {
            var added = await _favoriteService.ToggleAsync(User.GetUserId()!, tourId);
            TempData["Success"] = added ? "Favorilere eklendi." : "Favorilerden kaldırıldı.";

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);
            return RedirectToAction("Detail", "Tours", new { id = tourId });
        }
    }
}
