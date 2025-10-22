using WEB_353503_BAHMAT.Domain.Entities;
using WEB_353503_BAHMAT.Domain.Models;
using WEB_353503_BAHMAT.UI.Services.CategoryService;
using WEB_353503_BAHMAT.UI.Services.FIleService;

namespace WEB_353503_BAHMAT.UI.Services.ElectronicsService
{
    public class ApiElectronicsService : IElectronicsService
    {
        private readonly HttpClient _httpClient;
        private readonly IFileService _fileService;

        public ApiElectronicsService(HttpClient httpClient, IFileService fileService)
        {
            _httpClient = httpClient;
            _fileService = fileService;
        }

        public async Task<ResponseData<ListModel<Electronics>>> GetProductListAsync(string? categoryNormalizedName, int pageNo = 1, int pageSize = int.MaxValue)
        {
            string url = $"electronics/categories/{categoryNormalizedName}?pageNo={pageNo}&pageSize={pageSize}";
            var result = await _httpClient.GetFromJsonAsync<ResponseData<ListModel<Electronics>>>(url);
            return result ?? new ResponseData<ListModel<Electronics>>();
        }

        public async Task<ResponseData<Electronics>> GetProductByIdAsync(int id)
        {
            var result = await _httpClient.GetFromJsonAsync<ResponseData<Electronics>>($"electronics/{id}");
            return result ?? new ResponseData<Electronics>();
        }

        public async Task<ResponseData<Electronics>> CreateProductAsync(Electronics product, IFormFile? formFile)
        {
            HttpResponseMessage response;

            if (formFile != null)
            {
                var imageUrl = await _fileService.SaveFileAsync(formFile);
                if (!string.IsNullOrEmpty(imageUrl))
                {
                    product.ImagePath = imageUrl;
                }
            }

            response = await _httpClient.PostAsJsonAsync("electronics", product);

            if (response.IsSuccessStatusCode)
            {
                var responseData = await response.Content.ReadFromJsonAsync<ResponseData<Electronics>>();
                return responseData ?? new ResponseData<Electronics>();
            }
            else
            {
                throw new HttpRequestException($"Error creating electronics: {response.ReasonPhrase}");
            }
        }

        public async Task UpdateProductAsync(int id, Electronics product, IFormFile? formFile)
        {
            HttpResponseMessage response;

            if (formFile != null)
            {
                var imageUrl = await _fileService.SaveFileAsync(formFile);
                if (!string.IsNullOrEmpty(imageUrl))
                {
                    product.ImagePath = imageUrl;
                }
            }

            response = await _httpClient.PutAsJsonAsync($"electronics/{id}", product);

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"Error updating electronics: {response.ReasonPhrase}");
            }
        }

        public async Task DeleteProductAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"electronics/{id}");
            response.EnsureSuccessStatusCode();
        }
    }
}
