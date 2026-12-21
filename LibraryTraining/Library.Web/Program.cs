using System.Globalization;
using Library.Data;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Localization.Routing;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Подключаем локализацию
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

builder.Services.AddRazorPages(options =>
{
    options.Conventions.AddPageRoute("/Index", "{culture:regex(^(ru|en|fr)$)}");
    options.Conventions.AddPageRoute("/Archive", "{culture:regex(^(ru|en|fr)$)}/archive");
});

// 2. Регистрируем базу данных SQLite
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=library.db";
builder.Services.AddDbContext<LibraryDbContext>(options =>
    options.UseSqlite(connectionString));

var app = builder.Build();

// Применяем миграции / создаём БД при старте
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
    db.Database.Migrate();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// 3. Настраиваем поддерживаемые языки (ru, en, fr)
var supportedCultures = new[] { new CultureInfo("ru"), new CultureInfo("en"), new CultureInfo("fr") };
var localizationOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("ru"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
};
localizationOptions.RequestCultureProviders.Insert(0, new RouteDataRequestCultureProvider
{
    RouteDataStringKey = "culture",
    UIRouteDataStringKey = "culture"
});

app.UseRequestLocalization(localizationOptions);

app.UseAuthorization();
app.MapRazorPages();

// 4. Запускаем веб-сервер
app.Run();
