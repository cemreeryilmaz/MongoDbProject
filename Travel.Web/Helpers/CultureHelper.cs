using System.Globalization;

namespace Travel.Web.Helpers
{
    public static class CultureHelper
    {
        public static string CurrentLang =>
            CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.ToLowerInvariant();
    }
}
