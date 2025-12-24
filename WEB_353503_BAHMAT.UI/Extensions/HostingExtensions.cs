using WEB_353503_BAHMAT.UI.Controllers;
using WEB_353503_BAHMAT.UI.HelperClasses;
using WEB_353503_BAHMAT.UI.Services.Authentication;
using WEB_353503_BAHMAT.UI.Services.CategoryService;
using WEB_353503_BAHMAT.UI.Services.ElectronicsService;
using WEB_353503_BAHMAT.UI.Services.FIleService;

namespace WEB_353503_BAHMAT.UI.Extensions
{
    public static class HostingExtensions  
    {
        public static void RegisterCustomServices(this WebApplicationBuilder builder)
        {
            // В классе HostingExtensions зарегистрируйте конфигурацию Keycloak
            builder.Services.Configure<KeycloakData>(builder.Configuration.GetSection("Keycloak"));
            
            builder.Services.AddHttpClient<ICategoryService, ApiCategoryService>(client =>
            {
                string baseAddress = builder.Configuration["UriData:ApiUri"] ?? "https://localhost:7002/api/";
                client.BaseAddress = new Uri(baseAddress);
            });

            builder.Services.AddHttpClient<IElectronicsService, ApiElectronicsService>(client =>
            {
                string baseAddress = builder.Configuration["UriData:ApiUri"] ?? "https://localhost:7002/api/";
                client.BaseAddress = new Uri(baseAddress);
            });

            builder.Services.AddHttpClient<IFileService, ApiFileService>(opt =>
            {
                opt.BaseAddress = new Uri(builder.Configuration["UriData:ApiUri"] + "Files");
            });

            // Регистрация ITokenAccessor
            builder.Services.AddHttpClient<ITokenAccessor, KeycloakTokenAccessor>();

            // Регистрация HttpClient для AccountController (для работы с Keycloak Admin API)
            builder.Services.AddHttpClient<AccountController>();
        }
    }
}
