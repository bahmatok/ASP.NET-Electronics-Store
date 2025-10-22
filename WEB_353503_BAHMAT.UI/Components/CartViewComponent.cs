using Microsoft.AspNetCore.Mvc;

namespace WEB_353503_BAHMAT.UI.Components
{
    public class CartViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
