using Main.Services;
using Microsoft.AspNetCore.DataProtection;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
builder.Services.AddDataProtection().SetApplicationName("SharedAuthApp")
    .PersistKeysToFileSystem(new DirectoryInfo("/keys"));
builder.Services.AddAuthentication("Identity.Application")
    .AddCookie("Identity.Application", cookie =>
    {
        cookie.Cookie.Name = "SharedIdentityCookie";
        cookie.Cookie.Path = "/";
        cookie.Events.OnRedirectToLogin = context =>
        {
            var next = "/Demo" + context.Request.Path + context.Request.QueryString;
            context.Response.Redirect("/Identity/Account/Login?ReturnUrl=" + Uri.EscapeDataString(next));
            return Task.CompletedTask;
        };
    });
var app = builder.Build();
app.UsePortfolioLanguages();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();
app.Run();
