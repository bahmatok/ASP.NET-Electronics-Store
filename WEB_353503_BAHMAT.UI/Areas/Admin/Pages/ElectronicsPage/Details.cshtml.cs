using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WEB_353503_BAHMAT.Domain.Entities;
using WEB_353503_BAHMAT.UI.Services.ElectronicsService;

namespace WEB_353503_BAHMAT.UI.Areas.Admin.Pages.ElectronicsPage
{
    [Authorize(Policy = "admin")]
    public class DetailsModel : PageModel
    {
        private readonly IElectronicsService _electronicsService;

        public DetailsModel(IElectronicsService electronicsService)
        {
            _electronicsService = electronicsService;
        }

        public Electronics Electronics { get; set; } = new Electronics();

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
            return Page();
        }
    }
}
