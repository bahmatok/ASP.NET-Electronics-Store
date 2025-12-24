using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WEB_353503_BAHMAT.UI.Extensions;
using WEB_353503_BAHMAT.UI.Services.CategoryService;
using WEB_353503_BAHMAT.UI.Services.ElectronicsService;

namespace WEB_353503_BAHMAT.UI.Controllers
{
    [Route("Catalog")]
    public class ProductController : Controller
    {
        private readonly IElectronicsService _electroncsService;
        private readonly ICategoryService _categoryService;
        private readonly IConfiguration _configuration;

        public ProductController(
            IElectronicsService electroncsService,
            ICategoryService categoryService,
            IConfiguration configuration)
        {
            _electroncsService = electroncsService;
            _categoryService = categoryService;
            _configuration = configuration;
        }

        [Route("")]
        [Route("{category?}")]
        public async Task<IActionResult> Index(string? category, int pageNo = 1)
        {
            var categoriesResponse = await _categoryService.GetCategoryListAsync();
            if (!categoriesResponse.Successfull || categoriesResponse.Data == null)
            {
                return NotFound("Categories could not be loaded.");
            }

            ViewBag.Categories = categoriesResponse.Data;

            var productResponse = await _electroncsService.GetProductListAsync(category, pageNo, 3);
            if (!productResponse.Successfull)
            {
                return NotFound(productResponse.ErrorMessage);
            }

            var currentCategory = category;
            if (string.IsNullOrEmpty(currentCategory))
            {
                currentCategory = "Вся Электроника";
            }
            else
            {
                var selectedCategory = categoriesResponse.Data?.FirstOrDefault(c => c.NormalizedName == currentCategory);
                currentCategory = selectedCategory?.Name ?? "Вся Электроника";
            }

            ViewBag.CurrentCategory = currentCategory;
            ViewBag.CurrentPage = pageNo;
            ViewBag.TotalPages = productResponse.Data?.TotalPages ?? 0;

            // Проверка на Ajax-запрос
            if (Request.IsAjaxRequest())
            {
                return PartialView("_ListPartial", productResponse.Data);
            }

            return View(productResponse.Data);
        }
    }
}
