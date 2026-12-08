using System.Diagnostics;
using Microsoft.Data.SqlClient;
using VelosipedDrive.Models;

namespace VelosipedDrive.Services
{
    /// <summary>
    /// Предоставляет методы чтения, добавления, изменения и удаления товаров и связанных справочников.
    /// </summary>
    public class ProductRepository
    {
        /// <summary>
        /// Загружает полный перечень товаров с объединением связанных справочных таблиц.
        /// </summary>
        /// <returns>Список товаров каталога.</returns>
        public List<ProductItem> GetAllProducts()
        {
            Stopwatch timer = DiagnosticsLogger.StartOperationTimer();
            List<ProductItem> products = new List<ProductItem>();
            const string query = @"
                SELECT
                    p.Id,
                    p.Article,
                    p.Name,
                    p.UnitId,
                    u.Name AS UnitName,
                    p.Price,
                    p.SupplierId,
                    s.Name AS SupplierName,
                    p.ManufacturerId,
                    m.Name AS ManufacturerName,
                    p.CategoryId,
                    c.Name AS CategoryName,
                    p.Discount,
                    p.StockQuantity,
                    ISNULL(p.Description, N'') AS Description,
                    p.ImagePath
                FROM dbo.Products p
                INNER JOIN dbo.Units u ON p.UnitId = u.Id
                INNER JOIN dbo.Suppliers s ON p.SupplierId = s.Id
                INNER JOIN dbo.Manufacturers m ON p.ManufacturerId = m.Id
                INNER JOIN dbo.Categories c ON p.CategoryId = c.Id
                ORDER BY p.Id;";

            using (SqlConnection connection = DatabaseContext.OpenConnection())
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            products.Add(MapProduct(reader));
                        }
                    }
                }
            }

            DiagnosticsLogger.StopOperationTimer($"GetAllProducts ({products.Count} шт.)", timer);
            return products;
        }

        /// <summary>
        /// Загружает актуальные данные конкретного товара по его идентификатору.
        /// </summary>
        /// <param name="productId">Идентификатор товара.</param>
        /// <returns>Актуальный объект товара или null, если товар не найден.</returns>
        public ProductItem? GetProductById(int productId)
        {
            const string query = @"
                SELECT
                    p.Id,
                    p.Article,
                    p.Name,
                    p.UnitId,
                    u.Name AS UnitName,
                    p.Price,
                    p.SupplierId,
                    s.Name AS SupplierName,
                    p.ManufacturerId,
                    m.Name AS ManufacturerName,
                    p.CategoryId,
                    c.Name AS CategoryName,
                    p.Discount,
                    p.StockQuantity,
                    ISNULL(p.Description, N'') AS Description,
                    p.ImagePath
                FROM dbo.Products p
                INNER JOIN dbo.Units u ON p.UnitId = u.Id
                INNER JOIN dbo.Suppliers s ON p.SupplierId = s.Id
                INNER JOIN dbo.Manufacturers m ON p.ManufacturerId = m.Id
                INNER JOIN dbo.Categories c ON p.CategoryId = c.Id
                WHERE p.Id = @ProductId;";

            using (SqlConnection connection = DatabaseContext.OpenConnection())
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ProductId", productId);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return MapProduct(reader);
                        }
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Загружает список категорий товаров для выпадающего списка.
        /// </summary>
        /// <returns>Список категорий.</returns>
        public List<LookupItem> GetCategories()
        {
            return LoadLookup("SELECT Id, Name FROM dbo.Categories ORDER BY Name;");
        }

        /// <summary>
        /// Загружает список поставщиков для выпадающего списка.
        /// </summary>
        /// <returns>Список поставщиков.</returns>
        public List<LookupItem> GetSuppliers()
        {
            return LoadLookup("SELECT Id, Name FROM dbo.Suppliers ORDER BY Name;");
        }

        /// <summary>
        /// Загружает список производителей для выпадающего списка.
        /// </summary>
        /// <returns>Список производителей.</returns>
        public List<LookupItem> GetManufacturers()
        {
            return LoadLookup("SELECT Id, Name FROM dbo.Manufacturers ORDER BY Name;");
        }

        /// <summary>
        /// Генерирует следующий свободный уникальный артикул для нового товара.
        /// </summary>
        /// <returns>Уникальный артикул товара.</returns>
        public string GenerateNextArticle()
        {
            using (SqlConnection connection = DatabaseContext.OpenConnection())
            {
                const string countQuery = "SELECT ISNULL(MAX(Id), 0) + 1 FROM dbo.Products;";
                using (SqlCommand command = new SqlCommand(countQuery, connection))
                {
                    int nextNumber = Convert.ToInt32(command.ExecuteScalar());
                    string candidate = $"BK{nextNumber:D4}";
                    while (ArticleExists(connection, candidate, null))
                    {
                        nextNumber++;
                        candidate = $"BK{nextNumber:D4}";
                    }

                    return candidate;
                }
            }
        }

        /// <summary>
        /// Добавляет новый товар в базу данных, предварительно разрешая справочные значения в 3НФ.
        /// </summary>
        /// <param name="product">Заполненная модель товара.</param>
        /// <returns>Присвоенный базой данных идентификатор товара.</returns>
        public int InsertProduct(ProductItem product)
        {
            Stopwatch timer = DiagnosticsLogger.StartOperationTimer();
            using (SqlConnection connection = DatabaseContext.OpenConnection())
            {
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    if (ArticleExists(connection, product.Article, null, transaction))
                    {
                        throw new InvalidOperationException($"Товар с артикулом «{product.Article}» уже существует в базе данных.");
                    }

                    int unitId = EnsureLookupId(connection, transaction, "Units", product.UnitName);
                    int manufacturerId = EnsureLookupId(connection, transaction, "Manufacturers", product.ManufacturerName);

                    const string insertQuery = @"
                        INSERT INTO dbo.Products
                            (Article, Name, UnitId, Price, SupplierId, ManufacturerId, CategoryId, Discount, StockQuantity, Description, ImagePath)
                        OUTPUT INSERTED.Id
                        VALUES
                            (@Article, @Name, @UnitId, @Price, @SupplierId, @ManufacturerId, @CategoryId, @Discount, @StockQuantity, @Description, @ImagePath);";

                    using (SqlCommand command = new SqlCommand(insertQuery, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@Article", product.Article.Trim());
                        command.Parameters.AddWithValue("@Name", product.Name.Trim());
                        command.Parameters.AddWithValue("@UnitId", unitId);
                        command.Parameters.AddWithValue("@Price", product.Price);
                        command.Parameters.AddWithValue("@SupplierId", product.SupplierId);
                        command.Parameters.AddWithValue("@ManufacturerId", manufacturerId);
                        command.Parameters.AddWithValue("@CategoryId", product.CategoryId);
                        command.Parameters.AddWithValue("@Discount", product.Discount);
                        command.Parameters.AddWithValue("@StockQuantity", product.StockQuantity);
                        command.Parameters.AddWithValue("@Description", product.Description.Trim());
                        command.Parameters.AddWithValue("@ImagePath", (object?)product.ImagePath ?? DBNull.Value);

                        int newId = Convert.ToInt32(command.ExecuteScalar());
                        transaction.Commit();
                        DiagnosticsLogger.StopOperationTimer($"InsertProduct (Id={newId})", timer);
                        return newId;
                    }
                }
            }
        }

        /// <summary>
        /// Обновляет существующий товар в базе данных.
        /// </summary>
        /// <param name="product">Обновленная модель товара.</param>
        public void UpdateProduct(ProductItem product)
        {
            Stopwatch timer = DiagnosticsLogger.StartOperationTimer();
            using (SqlConnection connection = DatabaseContext.OpenConnection())
            {
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    if (ArticleExists(connection, product.Article, product.Id, transaction))
                    {
                        throw new InvalidOperationException($"Другой товар уже использует артикул «{product.Article}».");
                    }

                    int unitId = EnsureLookupId(connection, transaction, "Units", product.UnitName);
                    int manufacturerId = EnsureLookupId(connection, transaction, "Manufacturers", product.ManufacturerName);

                    const string updateQuery = @"
                        UPDATE dbo.Products
                        SET
                            Article = @Article,
                            Name = @Name,
                            UnitId = @UnitId,
                            Price = @Price,
                            SupplierId = @SupplierId,
                            ManufacturerId = @ManufacturerId,
                            CategoryId = @CategoryId,
                            Discount = @Discount,
                            StockQuantity = @StockQuantity,
                            Description = @Description,
                            ImagePath = @ImagePath
                        WHERE Id = @Id;";

                    using (SqlCommand command = new SqlCommand(updateQuery, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@Id", product.Id);
                        command.Parameters.AddWithValue("@Article", product.Article.Trim());
                        command.Parameters.AddWithValue("@Name", product.Name.Trim());
                        command.Parameters.AddWithValue("@UnitId", unitId);
                        command.Parameters.AddWithValue("@Price", product.Price);
                        command.Parameters.AddWithValue("@SupplierId", product.SupplierId);
                        command.Parameters.AddWithValue("@ManufacturerId", manufacturerId);
                        command.Parameters.AddWithValue("@CategoryId", product.CategoryId);
                        command.Parameters.AddWithValue("@Discount", product.Discount);
                        command.Parameters.AddWithValue("@StockQuantity", product.StockQuantity);
                        command.Parameters.AddWithValue("@Description", product.Description.Trim());
                        command.Parameters.AddWithValue("@ImagePath", (object?)product.ImagePath ?? DBNull.Value);

                        command.ExecuteNonQuery();
                        transaction.Commit();
                        DiagnosticsLogger.StopOperationTimer($"UpdateProduct (Id={product.Id})", timer);
                    }
                }
            }
        }

        /// <summary>
        /// Проверяет, включен ли товар в какой-либо оформленный заказ.
        /// </summary>
        /// <param name="productId">Идентификатор товара.</param>
        /// <returns>True, если товар присутствует хотя бы в одном заказе.</returns>
        public bool IsProductInAnyOrder(int productId)
        {
            const string query = "SELECT COUNT(*) FROM dbo.OrderItems WHERE ProductId = @ProductId;";
            using (SqlConnection connection = DatabaseContext.OpenConnection())
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ProductId", productId);
                    int count = Convert.ToInt32(command.ExecuteScalar());
                    return count > 0;
                }
            }
        }

        /// <summary>
        /// Проверяет, используется ли указанный путь к изображению другим товаром в базе данных.
        /// </summary>
        /// <param name="imagePath">Относительный путь к изображению.</param>
        /// <param name="excludingProductId">Идентификатор исключаемого товара.</param>
        /// <returns>True, если путь используется другим товаром.</returns>
        public bool IsImageReferencedByOtherProduct(string imagePath, int excludingProductId)
        {
            const string query = "SELECT COUNT(*) FROM dbo.Products WHERE ImagePath = @ImagePath AND Id <> @ProductId;";
            using (SqlConnection connection = DatabaseContext.OpenConnection())
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ImagePath", imagePath);
                    command.Parameters.AddWithValue("@ProductId", excludingProductId);
                    int count = Convert.ToInt32(command.ExecuteScalar());
                    return count > 0;
                }
            }
        }

        /// <summary>
        /// Удаляет товар из базы данных при условии отсутствия его в заказах.
        /// </summary>
        /// <param name="productId">Идентификатор удаляемого товара.</param>
        public void DeleteProduct(int productId)
        {
            if (IsProductInAnyOrder(productId))
            {
                throw new InvalidOperationException("Невозможно удалить товар, так как он присутствует в одном или нескольких заказах.");
            }

            Stopwatch timer = DiagnosticsLogger.StartOperationTimer();
            using (SqlConnection connection = DatabaseContext.OpenConnection())
            {
                const string deleteQuery = "DELETE FROM dbo.Products WHERE Id = @ProductId;";
                using (SqlCommand command = new SqlCommand(deleteQuery, connection))
                {
                    command.Parameters.AddWithValue("@ProductId", productId);
                    command.ExecuteNonQuery();
                }
            }

            DiagnosticsLogger.StopOperationTimer($"DeleteProduct (Id={productId})", timer);
        }

        private static ProductItem MapProduct(SqlDataReader reader)
        {
            return new ProductItem
            {
                Id = reader.GetInt32(0),
                Article = reader.GetString(1),
                Name = reader.GetString(2),
                UnitId = reader.GetInt32(3),
                UnitName = reader.GetString(4),
                Price = reader.GetDecimal(5),
                SupplierId = reader.GetInt32(6),
                SupplierName = reader.GetString(7),
                ManufacturerId = reader.GetInt32(8),
                ManufacturerName = reader.GetString(9),
                CategoryId = reader.GetInt32(10),
                CategoryName = reader.GetString(11),
                Discount = reader.GetDecimal(12),
                StockQuantity = reader.GetInt32(13),
                Description = reader.GetString(14),
                ImagePath = reader.IsDBNull(15) ? null : reader.GetString(15)
            };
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

        private static bool ArticleExists(SqlConnection connection, string article, int? excludeId, SqlTransaction? transaction = null)
        {
            const string query = "SELECT COUNT(*) FROM dbo.Products WHERE Article = @Article AND (@ExcludeId IS NULL OR Id <> @ExcludeId);";
            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@Article", article.Trim());
                command.Parameters.AddWithValue("@ExcludeId", (object?)excludeId ?? DBNull.Value);
                int count = Convert.ToInt32(command.ExecuteScalar());
                return count > 0;
            }
        }

        // Гарантирует соблюдение 3НФ при вводе нового значения единицы измерения или производителя в текстовое поле.
        private static int EnsureLookupId(SqlConnection connection, SqlTransaction transaction, string tableName, string value)
        {
            string trimmed = value.Trim();
            string selectQuery = $"SELECT Id FROM dbo.{tableName} WHERE Name = @Name;";
            using (SqlCommand selectCmd = new SqlCommand(selectQuery, connection, transaction))
            {
                selectCmd.Parameters.AddWithValue("@Name", trimmed);
                object? existing = selectCmd.ExecuteScalar();
                if (existing != null && existing != DBNull.Value)
                {
                    return Convert.ToInt32(existing);
                }
            }

            string insertQuery = $"INSERT INTO dbo.{tableName} (Name) OUTPUT INSERTED.Id VALUES (@Name);";
            using (SqlCommand insertCmd = new SqlCommand(insertQuery, connection, transaction))
            {
                insertCmd.Parameters.AddWithValue("@Name", trimmed);
                return Convert.ToInt32(insertCmd.ExecuteScalar());
            }
        }
    }
}
