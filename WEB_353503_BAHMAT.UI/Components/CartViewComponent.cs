using Microsoft.AspNetCore.Mvc;
using WEB_353503_BAHMAT.Domain.Entities;

namespace WEB_353503_BAHMAT.UI.Components
{
    public class CartViewComponent : ViewComponent
    {
        private readonly Cart _cart;

        public CartViewComponent(Cart cart)
        {
            _cart = cart;
        }

        public IViewComponentResult Invoke()
        {
            return View(_cart);
        }
    }
}
