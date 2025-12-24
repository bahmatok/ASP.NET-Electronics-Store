using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using WEB_353503_BAHMAT.Domain.Entities;
using WEB_353503_BAHMAT.UI.Services.CategoryService;
using WEB_353503_BAHMAT.UI.Services.ElectronicsService;
using System.Net.Http.Headers;
using System.IO;

namespace WEB_353503_BAHMAT.UI.Areas.Admin.Pages.ElectronicsPage
{
    [Authorize(Policy = "admin")]
    public class EditModel : PageModel
    {
        private readonly IElectronicsService _electronicsService;
        private readonly ICategoryService _categoryService;
        private readonly IHttpClientFactory _httpClientFactory;

        public EditModel(IElectronicsService electronicsService, ICategoryService categoryService, IHttpClientFactory httpClientFactory)
        {
            _electronicsService = electronicsService;
            _categoryService = categoryService;
            _httpClientFactory = httpClientFactory;
        }

        [BindProperty]
        public Electronics Electronics{ get; set; } = new Electronics();

        [BindProperty]
        public IFormFile? Upload { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var response = await _electronicsService.GetProductByIdAsync(id.Value);
            if (!response.Successfull || response.Data == null)
            {
                return NotFound();
            }
            Electronics = response.Data;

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

            if (Upload != null)
            {
                if (!string.IsNullOrEmpty(Electronics.ImagePath))
                {
                    await DeleteImageFromApiAsync(Electronics.ImagePath);
                }

                var imageUrl = await UploadImageToApiAsync(Upload);
                if (string.IsNullOrEmpty(imageUrl))
                {
                    ModelState.AddModelError("", "�� ������� ��������� �����������.");
                    return Page();
                }

                Electronics.ImagePath = imageUrl;
            }

            await _electronicsService.UpdateProductAsync(Electronics.Id, Electronics, Upload);

            return RedirectToPage("./Index");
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

        private async Task DeleteImageFromApiAsync(string imageUrl)
        {
            var client = _httpClientFactory.CreateClient();
            var apiUrl = "https://localhost:7002/api/files";

            var uri = new Uri(imageUrl);
            var fileName = Path.GetFileName(uri.LocalPath);

            var requestUri = $"{apiUrl}?fileName={fileName}";

            await client.DeleteAsync(requestUri);
        }
    }
}
