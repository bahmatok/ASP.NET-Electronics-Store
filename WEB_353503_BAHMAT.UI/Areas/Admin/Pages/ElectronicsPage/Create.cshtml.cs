using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using WEB_353503_BAHMAT.Domain.Entities;
using WEB_353503_BAHMAT.UI.Services.CategoryService;
using WEB_353503_BAHMAT.UI.Services.ElectronicsService;
using System.Net.Http.Headers;

namespace WEB_353503_BAHMAT.UI.Areas.Admin.Pages.ElectronicsPage
{
    [Authorize(Policy = "admin")]
    public class CreateModel : PageModel
    {
        private readonly IElectronicsService _electronicsService;
        private readonly ICategoryService _categoryService;
        private readonly IHttpClientFactory _httpClientFactory;

        public CreateModel(IElectronicsService electronicsService, ICategoryService categoryService, IHttpClientFactory httpClientFactory)
        {
            _electronicsService = electronicsService;
            _categoryService = categoryService;
            _httpClientFactory = httpClientFactory;
        }

        [BindProperty]
        public Electronics Electronics { get; set; } = new Electronics();

        [BindProperty]
        public IFormFile ImageFile { get; set; } = null!;

        public async Task<IActionResult> OnGetAsync()
        {
            var categoriesResponse = await _categoryService.GetCategoryListAsync();
            ViewData["CategoryId"] = new SelectList(categoriesResponse.Data, "Id", "Name");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (ImageFile != null)
            {
                var imageUrl = await UploadImageToApiAsync(ImageFile);
                if (string.IsNullOrEmpty(imageUrl))
                {
                    ModelState.AddModelError("", "�� ������� ��������� �����������.");
                    return Page();
                }

                Electronics.ImagePath = imageUrl;
            }

            var response = await _electronicsService.CreateProductAsync(Electronics, null);
            if (response.Successfull)
            {
                return RedirectToPage("./Index");
            }

            ModelState.AddModelError("", "�� ������� ������� ��������: " + response.ErrorMessage);
            return Page();
        }

        private async Task<string> UploadImageToApiAsync(IFormFile imageFile)
        {
            var client = _httpClientFactory.CreateClient();
            var apiUrl = "https://localhost:7002/api/files";

            using var content = new MultipartFormDataContent();
            using var fileStreamContent = new StreamContent(imageFile.OpenReadStream());
            fileStreamContent.Headers.ContentType = new MediaTypeHeaderValue(imageFile.ContentType);
            content.Add(fileStreamContent, "file", imageFile.FileName);

            var response = await client.PostAsync(apiUrl, content);

            if (response.IsSuccessStatusCode)
            {
                var imageUrl = await response.Content.ReadAsStringAsync();
                return imageUrl.Trim('"');
            }

            return "";
        }
    }
}
