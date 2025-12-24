using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Serilog;
using WEB_353503_BAHMAT.Domain.Entities;
using WEB_353503_BAHMAT.UI.Extensions;
using WEB_353503_BAHMAT.UI.HelperClasses;
using WEB_353503_BAHMAT.UI.Middleware;
using WEB_353503_BAHMAT.UI.Models;
using WEB_353503_BAHMAT.UI.Services.CartService;
using WEB_353503_BAHMAT.UI.Services.FIleService;

var builder = WebApplication.CreateBuilder(args);

// Настройка Serilog из конфигурации
builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .Enrich.FromLogContext());

builder.Services.Configure<UriData>(builder.Configuration.GetSection("UriData"));

// Регистрация HttpContextAccessor
builder.Services.AddHttpContextAccessor();

builder.RegisterCustomServices();

// Настройка аутентификации Keycloak
var keycloakData = builder.Configuration.GetSection("Keycloak").Get<KeycloakData>();
if (keycloakData == null)
{
    throw new InvalidOperationException("Keycloak configuration is missing");
}

// В классе Program добавьте аутентификацию Cookie и OpenIdConnect
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = "keycloak";
})
.AddCookie()
.AddOpenIdConnect("keycloak", options =>
{
    options.Authority = $"{keycloakData.Host}/auth/realms/{keycloakData.Realm}";
    options.ClientId = keycloakData.ClientId;
    options.ClientSecret = keycloakData.ClientSecret;
    options.ResponseType = "code";
    options.Scope.Add("openid"); // Customize scopes as needed
    options.SaveTokens = true;
    options.RequireHttpsMetadata = false; // позволяет обращаться к локальному Keycloak по http
    options.MetadataAddress = $"{keycloakData.Host}/realms/{keycloakData.Realm}/.well-known/openid-configuration";
});

// Добавить политику авторизации
builder.Services.AddAuthorization(opt =>
    opt.AddPolicy("admin", p => p.RequireRole("POWER-USER")));

// Регистрация LocalFileService для сохранения файлов локально (для аватаров)
// ApiFileService остается для работы с API через HttpClient
builder.Services.AddScoped<LocalFileService>();

// Регистрация сессий для корзины
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Регистрация корзины как Scoped сервиса
builder.Services.AddScoped<Cart, SessionCart>();

builder.Services.AddRazorPages();

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseHttpsRedirection();

app.UseRouting();

// Регистрация Middleware для логирования запросов с кодом состояния не 2XX
app.UseMiddleware<ErrorLoggingMiddleware>();

app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages()
    .RequireAuthorization("admin");

app.Run();

// Закрытие и очистка Serilog при завершении приложения
Log.CloseAndFlush();




