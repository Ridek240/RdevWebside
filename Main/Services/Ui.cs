using Microsoft.AspNetCore.Localization;
using System.Globalization;

namespace Main.Services;

public static class Ui
{
    public static string Lang => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
    public static string T(string pl, string en) => Lang == "pl" ? pl : en;

    public static void UsePortfolioLanguages(this WebApplication app)
    {
        var options = new RequestLocalizationOptions()
            .SetDefaultCulture("en").AddSupportedCultures("pl", "en").AddSupportedUICultures("pl", "en");
        options.RequestCultureProviders = [new CookieRequestCultureProvider(), new AcceptLanguageHeaderRequestCultureProvider()];
        app.UseRequestLocalization(options);
    }
}
