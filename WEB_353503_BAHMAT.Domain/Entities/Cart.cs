using System.Linq;

namespace WEB_353503_BAHMAT.Domain.Entities
{
    /// <summary>
    /// Корзина заказов
    /// </summary>
    public class Cart
    {
        /// <summary>
        /// Список объектов в корзине
        /// key - идентификатор объекта
        /// </summary>
        public Dictionary<int, CartItem> CartItems { get; set; } = new();

        /// <summary>
        /// Добавить объект в корзину
        /// </summary>
        /// <param name="electronics">Добавляемый объект</param>
        public virtual void AddToCart(Electronics electronics)
        {
            if (CartItems.ContainsKey(electronics.Id))
            {
                CartItems[electronics.Id].Count++;
            }
            else
            {
                CartItems.Add(electronics.Id, new CartItem
                {
                    Item = electronics,
                    Count = 1
                });
            }
        }

        /// <summary>
        /// Удалить объект из корзины
        /// </summary>
        /// <param name="id">id удаляемого объекта</param>
        public virtual void RemoveItems(int id)
        {
            if (CartItems.ContainsKey(id))
            {
                CartItems.Remove(id);
            }
        }

        /// <summary>
        /// Очистить корзину
        /// </summary>
        public virtual void ClearAll()
        {
            CartItems.Clear();
        }

        /// <summary>
        /// Количество объектов в корзине
        /// </summary>
        public int Count => CartItems.Sum(item => item.Value.Count);

        /// <summary>
        /// Общая сумма заказа
        /// </summary>
        public double TotalPrice => CartItems.Sum(item => item.Value.Item.Price * item.Value.Count);
    }
}

