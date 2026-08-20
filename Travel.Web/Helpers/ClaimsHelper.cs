using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Travel.Web.Entities;

namespace Travel.Web.Helpers
{
    public static class ClaimsHelper
    {
        public static ClaimsPrincipal BuildPrincipal(User user)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id),
                new(ClaimTypes.Name, user.Email),
                new("FullName", user.FullName),
                new(ClaimTypes.Email, user.Email),
                new(ClaimTypes.Role, user.Role.ToString())
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            return new ClaimsPrincipal(identity);
        }

        public static string? GetUserId(this ClaimsPrincipal principal) =>
            principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        public static string GetFullName(this ClaimsPrincipal principal) =>
            principal.FindFirst("FullName")?.Value ?? "";
    }
}
