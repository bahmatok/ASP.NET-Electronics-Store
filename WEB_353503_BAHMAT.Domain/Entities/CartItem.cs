namespace WEB_353503_BAHMAT.Domain.Entities
{
    /// <summary>
    /// Элемент корзины заказов
    /// </summary>
    public class CartItem
    {
        /// <summary>
        /// Товар в корзине
        /// </summary>
        public Electronics Item { get; set; } = null!;

        /// <summary>
        /// Количество товара
        /// </summary>
        public int Count { get; set; }
    }
}

