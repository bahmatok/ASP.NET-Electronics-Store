using WEB_353503_BAHMAT.Domain.Entities;
using WEB_353503_BAHMAT.Domain.Models;

namespace WEB_353503_BAHMAT.UI.Services.CategoryService
{
    public class ApiCategoryService : ICategoryService
    {
        private readonly HttpClient _httpClient;

        public ApiCategoryService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ResponseData<List<Category>>> GetCategoryListAsync()
        {
            var result = await _httpClient.GetFromJsonAsync<ResponseData<List<Category>>>("categories");
            return result ?? new ResponseData<List<Category>>
            {
                Data = new List<Category>(),
                Successfull = false,
                ErrorMessage = "Failed to load categories."
            };
        }

    }
}
