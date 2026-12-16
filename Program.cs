using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using Microsoft.Extensions.WebEncoders;
using StudentTaskPlanner.Data;

// Українські формати чисел (кома в дробах) .
CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("uk-UA");
CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("uk-UA");

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://localhost:5050");
builder.Services.AddControllersWithViews();

// Без цього налаштування Razor записує кирилицю як &#x...; у HTML-коді сторінки.
builder.Services.Configure<WebEncoderOptions>(options =>
{
    options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All);
});

// Файл бази даних лежить в папці проекту поруч з Program.cs.
string dbPath = Path.Combine(builder.Environment.ContentRootPath, "planner.db");
DatabaseManager database = new DatabaseManager(dbPath);

// Створення таблиць і тестових даних при першому запуску.
DatabaseInitializer.Initialize(database);

// Один спільний об'єкт DatabaseManager для всіх контролерів.
builder.Services.AddSingleton(database);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
