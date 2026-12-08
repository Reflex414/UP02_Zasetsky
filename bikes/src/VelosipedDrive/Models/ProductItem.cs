using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using VelosipedDrive.Services;

namespace VelosipedDrive.Models
{
    /// <summary>
    /// Представляет товар каталога и его вычисляемые параметры отображения в списке.
    /// </summary>
    public class ProductItem
    {
        private static readonly Brush HighDiscountRowBrush = CreateFrozenBrush("#483D8B");
        private static readonly Brush OutOfStockRowBrush = CreateFrozenBrush("#C8C8C8");
        private static readonly Brush DefaultRowBrush = CreateFrozenBrush("#FFFFFF");
        private static readonly Brush DarkTextBrush = CreateFrozenBrush("#1F1F1F");
        private static readonly Brush LightTextBrush = CreateFrozenBrush("#FFFFFF");
        private static readonly Brush PriceBadgeBackgroundBrush = CreateFrozenBrush("#FFFFFF");
        private static readonly Brush TransparentBrush = Brushes.Transparent;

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
        /// Признак темного фона строки при скидке свыше 15%, когда товар есть в наличии.
        /// </summary>
        public bool IsHighDiscountHighlighted => StockQuantity > 0 && Discount > 15m;

        /// <summary>
        /// Цвет фона карточки товара согласно условиям подсветки (приоритет у отсутствия товара на складе).
        /// </summary>
        public Brush RowBackgroundBrush
        {
            get
            {
                // Отсутствие на складе проверяется первым, чтобы нулевые остатки всегда были заметны.
                if (StockQuantity == 0)
                {
                    return OutOfStockRowBrush;
                }

                if (Discount > 15m)
                {
                    return HighDiscountRowBrush;
                }

                return DefaultRowBrush;
            }
        }

        /// <summary>
        /// Цвет основного текста карточки для сохранения читаемости на фоне #483D8B.
        /// </summary>
        public Brush RowForegroundBrush => IsHighDiscountHighlighted ? LightTextBrush : DarkTextBrush;

        /// <summary>
        /// Подложка для блока цены, сохраняющая читаемость красного и черного шрифта на темном фоне #483D8B.
        /// </summary>
        public Brush PriceContainerBrush => IsHighDiscountHighlighted ? PriceBadgeBackgroundBrush : TransparentBrush;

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
