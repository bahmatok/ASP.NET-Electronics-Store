using WEB_353503_BAHMAT.UI.Services.CategoryService;
using WEB_353503_BAHMAT.UI.Services.ElectronicsService;
using WEB_353503_BAHMAT.UI.Services.FIleService;

namespace WEB_353503_BAHMAT.UI.Extensions
{
    public static class HostingExtensions  
    {
        public static void RegisterCustomServices(this WebApplicationBuilder builder)
        {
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
        }
    }
}
