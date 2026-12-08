namespace StroyMaterials.Models
{
    /// <summary>
    /// Позиция товара внутри заказа (связь между заказом и товаром в третьей нормальной форме).
    /// </summary>
    public class OrderItemEntry
    {
        /// <summary>
        /// Идентификатор товара.
        /// </summary>
        public int ProductId { get; set; }

        /// <summary>
        /// Артикул товара.
        /// </summary>
        public string Article { get; set; } = string.Empty;

        /// <summary>
        /// Наименование товара.
        /// </summary>
        public string ProductName { get; set; } = string.Empty;

        /// <summary>
        /// Количество единиц товара в заказе.
        /// </summary>
        public int Quantity { get; set; }
    }
}
