using System.Globalization;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using ParadiseHouseBuilder.Data;
using ParadiseHouseBuilder.Models;
using ParadiseHouseBuilder.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Tabela de preços (seção "Pricing" do appsettings.json) e a regra de cálculo.
builder.Services.Configure<PricingOptions>(builder.Configuration.GetSection(PricingOptions.SectionName));
builder.Services.AddSingleton<HousePriceCalculator>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// Idiomas disponíveis: português e inglês. Ambos mantêm a moeda brasileira.
var ptBR = (CultureInfo)new CultureInfo("pt-BR").Clone();
var enUS = (CultureInfo)new CultureInfo("en-US").Clone();

ptBR.NumberFormat.CurrencySymbol = "R$";
enUS.NumberFormat.CurrencySymbol = "R$";

var localizationOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(ptBR),
    SupportedCultures = new List<CultureInfo> { ptBR, enUS },
    SupportedUICultures = new List<CultureInfo> { ptBR, enUS }
};
localizationOptions.RequestCultureProviders.Insert(0, new CookieRequestCultureProvider
{
    CookieName = CookieRequestCultureProvider.DefaultCookieName
});
app.UseRequestLocalization(localizationOptions);

app.UseStaticFiles();

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
