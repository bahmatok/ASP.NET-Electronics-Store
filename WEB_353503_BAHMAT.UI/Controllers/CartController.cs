using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WEB_353503_BAHMAT.Domain.Entities;
using WEB_353503_BAHMAT.UI.Services.ElectronicsService;

namespace WEB_353503_BAHMAT.UI.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly IElectronicsService _electronicsService;
        private readonly Cart _cart;

        public CartController(IElectronicsService electronicsService, Cart cart)
        {
            _electronicsService = electronicsService;
            _cart = cart;
        }

        [Route("[controller]/add/{id:int}")]
        public async Task<ActionResult> Add(int id, string returnUrl)
        {
            var data = await _electronicsService.GetProductByIdAsync(id);
            if (data.Successfull && data.Data != null)
            {
                _cart.AddToCart(data.Data);
            }
            return Redirect(returnUrl);
        }

        public IActionResult Index()
        {
            return View(_cart);
        }

        [HttpPost]
        [Route("[controller]/remove/{id:int}")]
        public IActionResult Remove(int id, string returnUrl)
        {
            _cart.RemoveItems(id);
            return Redirect(returnUrl);
        }

        [HttpPost]
        [Route("[controller]/clear")]
        public IActionResult Clear(string returnUrl)
        {
            _cart.ClearAll();
            return Redirect(returnUrl);
        }
    }
}
