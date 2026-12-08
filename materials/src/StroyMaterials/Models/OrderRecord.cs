namespace StroyMaterials.Models
{
    /// <summary>
    /// Представляет заказ и его состав для отображения и редактирования.
    /// </summary>
    public class OrderRecord
    {
        /// <summary>
        /// Номер (идентификатор) заказа в базе данных.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Дата оформления заказа.
        /// </summary>
        public DateTime OrderDate { get; set; }

        /// <summary>
        /// Планируемая или фактическая дата доставки заказа.
        /// </summary>
        public DateTime DeliveryDate { get; set; }

        /// <summary>
        /// Идентификатор пункта выдачи.
        /// </summary>
        public int PickupPointId { get; set; }

        /// <summary>
        /// Текстовый адрес пункта выдачи.
        /// </summary>
        public string PickupPointAddress { get; set; } = string.Empty;

        /// <summary>
        /// Идентификатор клиента или null, если клиент не указан.
        /// </summary>
        public int? ClientId { get; set; }

        /// <summary>
        /// ФИО клиента.
        /// </summary>
        public string ClientFullName { get; set; } = string.Empty;

        /// <summary>
        /// Код для получения заказа.
        /// </summary>
        public int PickupCode { get; set; }

        /// <summary>
        /// Идентификатор статуса заказа.
        /// </summary>
        public int StatusId { get; set; }

        /// <summary>
        /// Наименование статуса заказа.
        /// </summary>
        public string StatusName { get; set; } = string.Empty;

        /// <summary>
        /// Список позиций товаров, входящих в заказ.
        /// </summary>
        public List<OrderItemEntry> Items { get; set; } = new List<OrderItemEntry>();

        /// <summary>
        /// Строка артикулов заказа в формате «Артикул, Количество, ...» для отображения согласно макету.
        /// </summary>
        public string OrderArticleText => string.Join(", ", Items.Select(item => $"{item.Article}, {item.Quantity}"));

        /// <summary>
        /// Дата заказа в отформатированном виде дд.ММ.гггг.
        /// </summary>
        public string FormattedOrderDate => OrderDate.ToString("dd.MM.yyyy");

        /// <summary>
        /// Дата доставки в отформатированном виде дд.ММ.гггг.
        /// </summary>
        public string FormattedDeliveryDate => DeliveryDate.ToString("dd.MM.yyyy");
    }
}
