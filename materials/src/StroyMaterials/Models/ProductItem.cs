using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using StroyMaterials.Services;

namespace StroyMaterials.Models
{
    /// <summary>
    /// Представляет товар каталога и его вычисляемые параметры отображения в списке.
    /// </summary>
    public class ProductItem
    {
        private static readonly Brush HighDiscountRowBrush = CreateFrozenBrush("#F4A460");
        private static readonly Brush OutOfStockRowBrush = CreateFrozenBrush("#ADD8E6");
        private static readonly Brush DefaultRowBrush = CreateFrozenBrush("#FFFFFF");
        private static readonly Brush DarkTextBrush = CreateFrozenBrush("#1F1F1F");

        /// <summary>
        /// Идентификатор товара в базе данных.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Уникальный артикул товара.
        /// </summary>
        public string Article { get; set; } = string.Empty;

        /// <summary>
        /// Наименование товара.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Идентификатор единицы измерения.
        /// </summary>
        public int UnitId { get; set; }

        /// <summary>
        /// Наименование единицы измерения.
        /// </summary>
        public string UnitName { get; set; } = string.Empty;

        /// <summary>
        /// Базовая цена товара без учета скидки.
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// Идентификатор поставщика.
        /// </summary>
        public int SupplierId { get; set; }

        /// <summary>
        /// Наименование поставщика.
        /// </summary>
        public string SupplierName { get; set; } = string.Empty;

        /// <summary>
        /// Идентификатор производителя.
        /// </summary>
        public int ManufacturerId { get; set; }

        /// <summary>
        /// Наименование производителя.
        /// </summary>
        public string ManufacturerName { get; set; } = string.Empty;

        /// <summary>
        /// Идентификатор категории товара.
        /// </summary>
        public int CategoryId { get; set; }

        /// <summary>
        /// Наименование категории товара.
        /// </summary>
        public string CategoryName { get; set; } = string.Empty;

        /// <summary>
        /// Действующая скидка в процентах.
        /// </summary>
        public decimal Discount { get; set; }

        /// <summary>
        /// Количество единиц товара на складе.
        /// </summary>
        public int StockQuantity { get; set; }

        /// <summary>
        /// Подробное описание товара.
        /// </summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Относительный путь к изображению товара или null при использовании заглушки.
        /// </summary>
        public string? ImagePath { get; set; }

        /// <summary>
        /// Заголовок карточки в формате «Категория товара | Наименование товара».
        /// </summary>
        public string HeaderText => $"{CategoryName} | {Name}";

        /// <summary>
        /// Признак наличия активной скидки (сниженной цены).
        /// </summary>
        public bool HasDiscount => Discount > 0m;

        /// <summary>
        /// Итоговая цена товара с учетом действующей скидки.
        /// </summary>
        public decimal FinalPrice => Math.Round(Price * (1m - Discount / 100m), 2, MidpointRounding.AwayFromZero);

        /// <summary>
        /// Отформатированная базовая цена товара.
        /// </summary>
        public string FormattedPrice => $"{Price:N2} ₽";

        /// <summary>
        /// Отформатированная итоговая цена товара.
        /// </summary>
        public string FormattedFinalPrice => $"{FinalPrice:N2} ₽";

        /// <summary>
        /// Отформатированное значение действующей скидки.
        /// </summary>
        public string FormattedDiscount => $"{Discount:0.##}%";

        /// <summary>
        /// Видимость блока с перечеркнутой и итоговой ценой при наличии скидки.
        /// </summary>
        public Visibility DiscountedPriceVisibility => HasDiscount ? Visibility.Visible : Visibility.Collapsed;

        /// <summary>
        /// Видимость обычной цены при отсутствии скидки.
        /// </summary>
        public Visibility RegularPriceVisibility => HasDiscount ? Visibility.Collapsed : Visibility.Visible;

        /// <summary>
        /// Цвет фона карточки товара: голубой при отсутствии на складе и #F4A460 при скидке свыше 12%.
        /// </summary>
        public Brush RowBackgroundBrush
        {
            get
            {
                // Отсутствие на складе проверяется первым для однозначной индикации нулевых остатков.
                if (StockQuantity == 0)
                {
                    return OutOfStockRowBrush;
                }

                if (Discount > 12m)
                {
                    return HighDiscountRowBrush;
                }

                return DefaultRowBrush;
            }
        }

        /// <summary>
        /// Цвет основного текста карточки товара.
        /// </summary>
        public Brush RowForegroundBrush => DarkTextBrush;

        /// <summary>
        /// Загруженное изображение товара или картинка-заглушка picture.png.
        /// </summary>
        public BitmapImage ProductImage => ImageStorageService.LoadProductBitmap(ImagePath);

        private static Brush CreateFrozenBrush(string hexColor)
        {
            SolidColorBrush brush = (SolidColorBrush)new BrushConverter().ConvertFromString(hexColor)!;
            brush.Freeze();
            return brush;
        }
    }
}
