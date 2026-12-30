using Main.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Main.Pages.Games;

public class IndexModel(Portfolio portfolio) : PageModel
{
    public Entry? Selected { get; private set; }
    public Entry[] Items { get; private set; } = [];
    public string Category { get; private set; } = "";

    public IActionResult OnGet(string? slug)
    {
        bool games = Request.Path.StartsWithSegments("/Games");
        Category = games ? Ui.T("Gry", "Games") : Ui.T("Projekty", "Projects");
        Items = portfolio.Entries.Where(e => e.Game == games).ToArray();
        if (games && string.Equals(slug, "HipocricitOath", StringComparison.OrdinalIgnoreCase))
            return LocalRedirectPermanent("/Games/hipocritical-oath");

        Selected = Items.FirstOrDefault(e => e.Slug.Equals(slug, StringComparison.OrdinalIgnoreCase));
        if (slug != null && Selected == null) return NotFound();
        ViewData["Title"] = Selected?.Name ?? Category;
        return Page();
    }
}
