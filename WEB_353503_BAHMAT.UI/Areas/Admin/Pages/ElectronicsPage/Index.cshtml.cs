using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WEB_353503_BAHMAT.Domain.Entities;
using WEB_353503_BAHMAT.UI.Services.ElectronicsService;

namespace WEB_353503_BAHMAT.UI.Areas.Admin.Pages.ElectronicsPage
{
    [Authorize(Policy = "admin")]
    public class IndexModel : PageModel
    {
        private readonly IElectronicsService _electronicsService;

        public IndexModel(IElectronicsService electronicsService)
        {
            _electronicsService = electronicsService;
        }

        public IList<Electronics> Electronics { get; set; } = new List<Electronics>();

        public async Task OnGetAsync()
        {
            var response = await _electronicsService.GetProductListAsync(null, 1);
            if (response.Successfull && response.Data != null)
            {
                Electronics = response.Data.Items;
            }
            else
            {
                Electronics = new List<Electronics>();
            }
        }
    }
}
