using Microsoft.AspNetCore.Http;
using WEB_353503_BAHMAT.Domain.Entities;
using WEB_353503_BAHMAT.UI.Extensions;

namespace WEB_353503_BAHMAT.UI.Services.CartService
{
    /// <summary>
    /// Сервис корзины заказов, работающий с сессией
    /// </summary>
    public class SessionCart : Cart
    {
        private const string CartSessionKey = "cart";
        private readonly ISession _session;

        public SessionCart(IHttpContextAccessor httpContextAccessor)
        {
            _session = httpContextAccessor.HttpContext?.Session ?? throw new InvalidOperationException("Session is not available");
            
            // Загружаем корзину из сессии при создании объекта
            var cart = _session.Get<Cart>(CartSessionKey);
            if (cart != null)
            {
                CartItems = cart.CartItems;
            }
        }

        public override void AddToCart(Electronics electronics)
        {
            base.AddToCart(electronics);
            SaveCart();
        }

        public override void RemoveItems(int id)
        {
            base.RemoveItems(id);
            SaveCart();
        }

        public override void ClearAll()
        {
            base.ClearAll();
            SaveCart();
        }

        private void SaveCart()
        {
            _session.Set(CartSessionKey, this);
        }
    }
}

