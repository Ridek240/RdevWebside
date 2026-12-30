namespace Main.Services;

public sealed record ProjectSection(string TitlePl, string TitleEn, string Pl, string En);

public sealed record Entry(string Slug, string Title, string[] Tags, string Status,
    string Pl, string En, string DetailPl, string DetailEn, string? Event,
    string? Video, string? Image, string? Link)
{
    public ProjectSection[] Sections { get; init; } = [];
    public bool Game => Event != null;
    public string Category => Game ? "Games" : "Projects";
    public string Path => $"/{Category}/{Slug}";
    public string? Cover => Video == null ? Image : $"https://i.ytimg.com/vi/{Video}/hqdefault.jpg";
    public string Name => Slug == "speech" ? Ui.T("Proceduralny syntezator mowy", Title) : Title;
    public string Badge => Status switch
    {
        "prototype" => Ui.T("Prototyp", "Prototype"),
        "published" => Ui.T("Opublikowana", "Published"),
        "active" => Ui.T("W rozwoju", "In development"),
        "jam" => "Game jam",
        "library" => Ui.T("Dostępna na GitHub", "Available on GitHub"),
        "app" or "doc" => Ui.T("Status nieokreślony", "Status unspecified"),
        _ => Status
    };
}

public class Portfolio(IWebHostEnvironment environment)
{
    public IReadOnlyList<Entry> Entries { get; } =
        System.Text.Json.JsonSerializer.Deserialize<Entry[]>(
            File.ReadAllText(System.IO.Path.Combine(environment.ContentRootPath, "Portfolio.json")),
            new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web))
        ?? throw new InvalidDataException("Portfolio.json");
}
