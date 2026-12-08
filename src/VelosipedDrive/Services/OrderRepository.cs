using System.Diagnostics;
using Microsoft.Data.SqlClient;
using VelosipedDrive.Models;

namespace VelosipedDrive.Services
{
    /// <summary>
    /// Предоставляет методы чтения, добавления, редактирования и удаления заказов и их позиций.
    /// </summary>
    public class OrderRepository
    {
        /// <summary>
        /// Загружает все заказы вместе с их составом из таблицы OrderItems.
        /// </summary>
        /// <returns>Список заказов.</returns>
        public List<OrderRecord> GetAllOrders()
        {
            Stopwatch timer = DiagnosticsLogger.StartOperationTimer();
            Dictionary<int, OrderRecord> ordersById = new Dictionary<int, OrderRecord>();

            const string ordersQuery = @"
                SELECT
                    o.Id,
                    o.OrderDate,
                    o.DeliveryDate,
                    o.PickupPointId,
                    pp.Address AS PickupPointAddress,
                    o.ClientId,
                    ISNULL(u.FullName, N'Не указан') AS ClientFullName,
                    o.PickupCode,
                    o.StatusId,
                    os.Name AS StatusName
                FROM dbo.Orders o
                INNER JOIN dbo.PickupPoints pp ON o.PickupPointId = pp.Id
                INNER JOIN dbo.OrderStatuses os ON o.StatusId = os.Id
                LEFT JOIN dbo.Users u ON o.ClientId = u.Id
                ORDER BY o.Id DESC;";

            const string itemsQuery = @"
                SELECT
                    oi.OrderId,
                    oi.ProductId,
                    p.Article,
                    p.Name,
                    oi.Quantity
                FROM dbo.OrderItems oi
                INNER JOIN dbo.Products p ON oi.ProductId = p.Id
                ORDER BY oi.Id;";

            using (SqlConnection connection = DatabaseContext.OpenConnection())
            {
                using (SqlCommand command = new SqlCommand(ordersQuery, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            OrderRecord record = MapOrderHeader(reader);
                            ordersById[record.Id] = record;
                        }
                    }
                }

                using (SqlCommand itemsCommand = new SqlCommand(itemsQuery, connection))
                {
                    using (SqlDataReader itemsReader = itemsCommand.ExecuteReader())
                    {
                        while (itemsReader.Read())
                        {
                            int orderId = itemsReader.GetInt32(0);
                            if (ordersById.TryGetValue(orderId, out OrderRecord? order))
                            {
                                order.Items.Add(new OrderItemEntry
                                {
                                    ProductId = itemsReader.GetInt32(1),
                                    Article = itemsReader.GetString(2),
                                    ProductName = itemsReader.GetString(3),
                                    Quantity = itemsReader.GetInt32(4)
                                });
                            }
                        }
                    }
                }
            }

            List<OrderRecord> result = ordersById.Values.ToList();
            DiagnosticsLogger.StopOperationTimer($"GetAllOrders ({result.Count} шт.)", timer);
            return result;
        }

        /// <summary>
        /// Загружает актуальные сведения о заказе по его идентификатору.
        /// </summary>
        /// <param name="orderId">Идентификатор заказа.</param>
        /// <returns>Запись заказа или null, если заказ не найден.</returns>
        public OrderRecord? GetOrderById(int orderId)
        {
            const string orderQuery = @"
                SELECT
                    o.Id,
                    o.OrderDate,
                    o.DeliveryDate,
                    o.PickupPointId,
                    pp.Address AS PickupPointAddress,
                    o.ClientId,
                    ISNULL(u.FullName, N'Не указан') AS ClientFullName,
                    o.PickupCode,
                    o.StatusId,
                    os.Name AS StatusName
                FROM dbo.Orders o
                INNER JOIN dbo.PickupPoints pp ON o.PickupPointId = pp.Id
                INNER JOIN dbo.OrderStatuses os ON o.StatusId = os.Id
                LEFT JOIN dbo.Users u ON o.ClientId = u.Id
                WHERE o.Id = @OrderId;";

            const string itemsQuery = @"
                SELECT
                    oi.ProductId,
                    p.Article,
                    p.Name,
                    oi.Quantity
                FROM dbo.OrderItems oi
                INNER JOIN dbo.Products p ON oi.ProductId = p.Id
                WHERE oi.OrderId = @OrderId
                ORDER BY oi.Id;";

            using (SqlConnection connection = DatabaseContext.OpenConnection())
            {
                OrderRecord? record = null;
                using (SqlCommand command = new SqlCommand(orderQuery, connection))
                {
                    command.Parameters.AddWithValue("@OrderId", orderId);
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            record = MapOrderHeader(reader);
                        }
                    }
                }

                if (record == null)
                {
                    return null;
                }

                using (SqlCommand itemsCommand = new SqlCommand(itemsQuery, connection))
                {
                    itemsCommand.Parameters.AddWithValue("@OrderId", orderId);
                    using (SqlDataReader itemsReader = itemsCommand.ExecuteReader())
                    {
                        while (itemsReader.Read())
                        {
                            record.Items.Add(new OrderItemEntry
                            {
                                ProductId = itemsReader.GetInt32(0),
                                Article = itemsReader.GetString(1),
                                ProductName = itemsReader.GetString(2),
                                Quantity = itemsReader.GetInt32(3)
                            });
                        }
                    }
                }

                return record;
            }
        }

        /// <summary>
        /// Загружает список возможных статусов заказа.
        /// </summary>
        /// <returns>Список статусов заказа.</returns>
        public List<LookupItem> GetOrderStatuses()
        {
            return LoadLookup("SELECT Id, Name FROM dbo.OrderStatuses ORDER BY Id;");
        }

        /// <summary>
        /// Загружает список пунктов выдачи заказов.
        /// </summary>
        /// <returns>Список адресов пунктов выдачи.</returns>
        public List<LookupItem> GetPickupPoints()
        {
            return LoadLookup("SELECT Id, Address AS Name FROM dbo.PickupPoints ORDER BY Id;");
        }

        /// <summary>
        /// Вычисляет следующий свободный код получения заказа.
        /// </summary>
        /// <returns>Целочисленный код для получения.</returns>
        public int GetNextPickupCode()
        {
            const string query = "SELECT ISNULL(MAX(PickupCode), 900) + 1 FROM dbo.Orders;";
            using (SqlConnection connection = DatabaseContext.OpenConnection())
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        /// <summary>
        /// Разбирает строку состава заказа вида «Артикул, Количество, ...» и проверяет наличие товаров в БД.
        /// </summary>
        /// <param name="orderArticleText">Строка артикулов заказа.</param>
        /// <returns>Список позиций заказа с привязкой к идентификаторам товаров.</returns>
        public List<OrderItemEntry> ParseAndValidateOrderArticles(string orderArticleText)
        {
            string[] tokens = orderArticleText
                .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(token => token.Trim())
                .Where(token => !string.IsNullOrWhiteSpace(token))
                .ToArray();

            if (tokens.Length == 0)
            {
                throw new InvalidOperationException("Укажите хотя бы один артикул товара в заказе (например: А112Т4, 1).");
            }

            // Допускается ввод либо одиночного артикула (по умолчанию 1 шт.), либо пар «Артикул, Количество».
            List<(string Article, int Quantity)> parsedPairs = new List<(string, int)>();
            if (tokens.Length == 1)
            {
                parsedPairs.Add((tokens[0], 1));
            }
            else
            {
                if (tokens.Length % 2 != 0)
                {
                    throw new InvalidOperationException(
                        "Неверный формат строки артикулов заказа.\nИспользуйте формат «Артикул, Количество» через запятую (например: А112Т4, 2, G843H5, 1).");
                }

                for (int i = 0; i < tokens.Length; i += 2)
                {
                    string article = tokens[i];
                    if (!int.TryParse(tokens[i + 1], out int quantity) || quantity <= 0)
                    {
                        throw new InvalidOperationException(
                            $"Некорректное количество «{tokens[i + 1]}» для артикула «{article}». Количество должно быть целым числом больше нуля.");
                    }

                    parsedPairs.Add((article, quantity));
                }
            }

            Dictionary<string, (int ProductId, string ProductName)> catalogByArticle = LoadArticleLookup();
            Dictionary<int, OrderItemEntry> aggregatedItems = new Dictionary<int, OrderItemEntry>();

            foreach ((string article, int quantity) pair in parsedPairs)
            {
                if (!catalogByArticle.TryGetValue(pair.article, out (int ProductId, string ProductName) foundProduct))
                {
                    throw new InvalidOperationException(
                        $"Товар с артикулом «{pair.article}» не найден в каталоге. Проверьте правильность написания артикула (включая кириллицу/латиницу).");
                }

                if (aggregatedItems.TryGetValue(foundProduct.ProductId, out OrderItemEntry? existing))
                {
                    existing.Quantity += pair.quantity;
                }
                else
                {
                    aggregatedItems[foundProduct.ProductId] = new OrderItemEntry
                    {
                        ProductId = foundProduct.ProductId,
                        Article = pair.article,
                        ProductName = foundProduct.ProductName,
                        Quantity = pair.quantity
                    };
                }
            }

            return aggregatedItems.Values.ToList();
        }

        /// <summary>
        /// Сохраняет новый заказ и его позиции в базе данных в рамках единой транзакции.
        /// </summary>
        /// <param name="order">Заполненная модель заказа.</param>
        /// <returns>Идентификатор созданного заказа.</returns>
        public int InsertOrder(OrderRecord order)
        {
            Stopwatch timer = DiagnosticsLogger.StartOperationTimer();
            using (SqlConnection connection = DatabaseContext.OpenConnection())
            {
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    const string insertOrderQuery = @"
                        INSERT INTO dbo.Orders
                            (OrderDate, DeliveryDate, PickupPointId, ClientId, PickupCode, StatusId)
                        OUTPUT INSERTED.Id
                        VALUES
                            (@OrderDate, @DeliveryDate, @PickupPointId, @ClientId, @PickupCode, @StatusId);";

                    int newOrderId;
                    using (SqlCommand command = new SqlCommand(insertOrderQuery, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@OrderDate", order.OrderDate.Date);
                        command.Parameters.AddWithValue("@DeliveryDate", order.DeliveryDate.Date);
                        command.Parameters.AddWithValue("@PickupPointId", order.PickupPointId);
                        command.Parameters.AddWithValue("@ClientId", (object?)order.ClientId ?? DBNull.Value);
                        command.Parameters.AddWithValue("@PickupCode", order.PickupCode);
                        command.Parameters.AddWithValue("@StatusId", order.StatusId);
                        newOrderId = Convert.ToInt32(command.ExecuteScalar());
                    }

                    InsertOrderItems(connection, transaction, newOrderId, order.Items);
                    transaction.Commit();
                    DiagnosticsLogger.StopOperationTimer($"InsertOrder (Id={newOrderId})", timer);
                    return newOrderId;
                }
            }
        }

        /// <summary>
        /// Обновляет заказ и заменяет его состав в базе данных в рамках транзакции.
        /// </summary>
        /// <param name="order">Обновленная модель заказа.</param>
        public void UpdateOrder(OrderRecord order)
        {
            Stopwatch timer = DiagnosticsLogger.StartOperationTimer();
            using (SqlConnection connection = DatabaseContext.OpenConnection())
            {
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    const string updateOrderQuery = @"
                        UPDATE dbo.Orders
                        SET
                            OrderDate = @OrderDate,
                            DeliveryDate = @DeliveryDate,
                            PickupPointId = @PickupPointId,
                            ClientId = @ClientId,
                            PickupCode = @PickupCode,
                            StatusId = @StatusId
                        WHERE Id = @OrderId;";

                    using (SqlCommand command = new SqlCommand(updateOrderQuery, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@OrderId", order.Id);
                        command.Parameters.AddWithValue("@OrderDate", order.OrderDate.Date);
                        command.Parameters.AddWithValue("@DeliveryDate", order.DeliveryDate.Date);
                        command.Parameters.AddWithValue("@PickupPointId", order.PickupPointId);
                        command.Parameters.AddWithValue("@ClientId", (object?)order.ClientId ?? DBNull.Value);
                        command.Parameters.AddWithValue("@PickupCode", order.PickupCode);
                        command.Parameters.AddWithValue("@StatusId", order.StatusId);
                        command.ExecuteNonQuery();
                    }

                    const string deleteItemsQuery = "DELETE FROM dbo.OrderItems WHERE OrderId = @OrderId;";
                    using (SqlCommand deleteCommand = new SqlCommand(deleteItemsQuery, connection, transaction))
                    {
                        deleteCommand.Parameters.AddWithValue("@OrderId", order.Id);
                        deleteCommand.ExecuteNonQuery();
                    }

                    InsertOrderItems(connection, transaction, order.Id, order.Items);
                    transaction.Commit();
                    DiagnosticsLogger.StopOperationTimer($"UpdateOrder (Id={order.Id})", timer);
                }
            }
        }

        /// <summary>
        /// Удаляет заказ и связанные с ним позиции из базы данных.
        /// </summary>
        /// <param name="orderId">Идентификатор удаляемого заказа.</param>
        public void DeleteOrder(int orderId)
        {
            Stopwatch timer = DiagnosticsLogger.StartOperationTimer();
            using (SqlConnection connection = DatabaseContext.OpenConnection())
            {
                const string deleteQuery = "DELETE FROM dbo.Orders WHERE Id = @OrderId;";
                using (SqlCommand command = new SqlCommand(deleteQuery, connection))
                {
                    command.Parameters.AddWithValue("@OrderId", orderId);
                    command.ExecuteNonQuery();
                }
            }

            DiagnosticsLogger.StopOperationTimer($"DeleteOrder (Id={orderId})", timer);
        }

        private static OrderRecord MapOrderHeader(SqlDataReader reader)
        {
            return new OrderRecord
            {
                Id = reader.GetInt32(0),
                OrderDate = reader.GetDateTime(1),
                DeliveryDate = reader.GetDateTime(2),
                PickupPointId = reader.GetInt32(3),
                PickupPointAddress = reader.GetString(4),
                ClientId = reader.IsDBNull(5) ? null : reader.GetInt32(5),
                ClientFullName = reader.GetString(6),
                PickupCode = reader.GetInt32(7),
                StatusId = reader.GetInt32(8),
                StatusName = reader.GetString(9)
            };
        }

        private static void InsertOrderItems(SqlConnection connection, SqlTransaction transaction, int orderId, List<OrderItemEntry> items)
        {
            const string insertItemQuery = @"
                INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity)
                VALUES (@OrderId, @ProductId, @Quantity);";

            foreach (OrderItemEntry item in items)
            {
                using (SqlCommand itemCommand = new SqlCommand(insertItemQuery, connection, transaction))
                {
                    itemCommand.Parameters.AddWithValue("@OrderId", orderId);
                    itemCommand.Parameters.AddWithValue("@ProductId", item.ProductId);
                    itemCommand.Parameters.AddWithValue("@Quantity", item.Quantity);
                    itemCommand.ExecuteNonQuery();
                }
            }
        }

        private static Dictionary<string, (int ProductId, string ProductName)> LoadArticleLookup()
        {
            Dictionary<string, (int, string)> map = new Dictionary<string, (int, string)>(StringComparer.OrdinalIgnoreCase);
            const string query = "SELECT Id, Article, Name FROM dbo.Products;";

            using (SqlConnection connection = DatabaseContext.OpenConnection())
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            map[reader.GetString(1).Trim()] = (reader.GetInt32(0), reader.GetString(2));
                        }
                    }
                }
            }

            return map;
        }

        private static List<LookupItem> LoadLookup(string query)
        {
            List<LookupItem> items = new List<LookupItem>();
            using (SqlConnection connection = DatabaseContext.OpenConnection())
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            items.Add(new LookupItem
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1)
                            });
                        }
                    }
                }
            }

            return items;
        }
    }
}
