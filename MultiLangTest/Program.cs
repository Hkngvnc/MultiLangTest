using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Localization.Routing;
using Microsoft.AspNetCore.Mvc.Razor;

var builder = WebApplication.CreateBuilder(args);

var supportedCultures = new[] { "tr", "en", "es" };

builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

builder.Services.AddControllersWithViews()
    .AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix)
    .AddDataAnnotationsLocalization();

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.SetDefaultCulture("tr")
        .AddSupportedCultures(supportedCultures)
        .AddSupportedUICultures(supportedCultures);

    options.RequestCultureProviders.Insert(0, new RouteDataRequestCultureProvider()
    {
        Options = options
    });
});

var app = builder.Build();

// ✅ Otomatik dil algılama (SEO)
app.Use(async (context, next) =>
{
    var path = context.Request.Path.Value;

    if (path == "/" || string.IsNullOrEmpty(path))
    {
        var lang = context.Request.Headers["Accept-Language"].ToString();
        string culture = "tr";

        if (lang.StartsWith("en"))
            culture = "en";
        else if (lang.StartsWith("es"))
            culture = "es";

        context.Response.Redirect($"/{culture}/home/index");
        return;
    }

    await next();
});

app.UseStaticFiles();
app.UseRouting();
app.UseRequestLocalization();

app.MapControllerRoute(
    name: "default",
    pattern: "{culture=tr}/{controller=Home}/{action=Index}/{id?}");

app.Run();
