using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using StroyMaterials.Models;
using StroyMaterials.Services;

namespace StroyMaterials.Views
{
    /// <summary>
    /// Окно добавления нового или редактирования существующего строительного материала.
    /// </summary>
    public partial class ProductEditWindow : Window
    {
        private readonly int? editingProductId;
        private readonly Action onSavedOrDeletedCallback;
        private readonly ProductRepository productRepository = new ProductRepository();
        private string? existingDatabaseImagePath;
        private string? pendingUploadedFilePath;
        private bool removeExistingImage;

        /// <summary>
        /// Инициализирует окно в режиме добавления (productId == null) или редактирования товара.
        /// </summary>
        /// <param name="productId">Идентификатор редактируемого товара или null для создания нового.</param>
        /// <param name="onSavedOrDeleted">Обратный вызов для обновления списка товаров после сохранения или удаления.</param>
        public ProductEditWindow(int? productId, Action onSavedOrDeleted)
        {
            editingProductId = productId;
            onSavedOrDeletedCallback = onSavedOrDeleted;
            InitializeComponent();
            LoadWindowIcon();
            LoadLookupLists();
            InitializeFormState();
        }

        private void LoadWindowIcon()
        {
            string iconPath = ImageStorageService.GetResourceFilePath("icon.ico");
            if (File.Exists(iconPath))
            {
                Icon = BitmapFrame.Create(new Uri(iconPath, UriKind.Absolute));
            }
        }

        private void LoadLookupLists()
        {
            CategoryComboBox.ItemsSource = productRepository.GetCategories();
            ManufacturerComboBox.ItemsSource = productRepository.GetManufacturers();
        }

        private void InitializeFormState()
        {
            if (editingProductId == null)
            {
                Title = "ООО «СтройМатериалы» — Добавление товара";
                HeaderTitleTextBlock.Text = "Добавление нового товара";
                IdFieldPanel.Visibility = Visibility.Collapsed;
                DeleteButton.Visibility = Visibility.Collapsed;

                ArticleTextBox.Text = productRepository.GenerateNextArticle();
                UnitTextBox.Text = "шт.";
                DiscountTextBox.Text = "0";
                StockQuantityTextBox.Text = "0";
                if (CategoryComboBox.Items.Count > 0)
                {
                    CategoryComboBox.SelectedIndex = 0;
                }

                if (ManufacturerComboBox.Items.Count > 0)
                {
                    ManufacturerComboBox.SelectedIndex = 0;
                }

                ProductPreviewImage.Source = ImageStorageService.LoadProductBitmap(null);
                return;
            }

            Title = "ООО «СтройМатериалы» — Редактирование товара";
            HeaderTitleTextBlock.Text = "Редактирование товара";
            IdFieldPanel.Visibility = Visibility.Visible;
            DeleteButton.Visibility = Visibility.Visible;

            ProductItem? product = productRepository.GetProductById(editingProductId.Value);
            if (product == null)
            {
                MessageBox.Show(
                    "Выбранный товар не найден в базе данных. Возможно, он был удален ранее.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                Close();
                return;
            }

            ProductIdTextBox.Text = product.Id.ToString(CultureInfo.InvariantCulture);
            ArticleTextBox.Text = product.Article;
            NameTextBox.Text = product.Name;
            CategoryComboBox.SelectedValue = product.CategoryId;
            ManufacturerComboBox.SelectedValue = product.ManufacturerId;
            SupplierTextBox.Text = product.SupplierName;
            PriceTextBox.Text = product.Price.ToString("0.00", CultureInfo.CurrentCulture);
            UnitTextBox.Text = product.UnitName;
            StockQuantityTextBox.Text = product.StockQuantity.ToString(CultureInfo.InvariantCulture);
            DiscountTextBox.Text = product.Discount.ToString("0.##", CultureInfo.CurrentCulture);
            DescriptionTextBox.Text = product.Description;

            existingDatabaseImagePath = product.ImagePath;
            ProductPreviewImage.Source = ImageStorageService.LoadProductBitmap(existingDatabaseImagePath);
            if (!string.IsNullOrWhiteSpace(existingDatabaseImagePath))
            {
                ImageInfoTextBlock.Text = $"Текущий файл: {existingDatabaseImagePath}";
            }
        }

        private void OnSelectImageButtonClick(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Выберите изображение товара",
                Filter = "Изображения (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp"
            };

            if (dialog.ShowDialog() != true)
            {
                return;
            }

            pendingUploadedFilePath = dialog.FileName;
            removeExistingImage = false;
            ProductPreviewImage.Source = ImageStorageService.LoadProductBitmap(pendingUploadedFilePath);
            ImageInfoTextBlock.Text = $"Выбран новый файл: {Path.GetFileName(pendingUploadedFilePath)} (будет сохранен в размере до 300×200 пикс.)";
        }

        private void OnClearImageButtonClick(object sender, RoutedEventArgs e)
        {
            pendingUploadedFilePath = null;
            removeExistingImage = true;
            ProductPreviewImage.Source = ImageStorageService.LoadProductBitmap(null);
            ImageInfoTextBlock.Text = "Изображение сброшено (будет использоваться заглушка picture.png).";
        }

        private void OnSaveButtonClick(object sender, RoutedEventArgs e)
        {
            if (!TryValidateAndBuildProduct(out ProductItem product))
            {
                return;
            }

            string? oldImageToDelete = null;
            string? newlySavedImagePath = null;

            try
            {
                if (!string.IsNullOrWhiteSpace(pendingUploadedFilePath))
                {
                    newlySavedImagePath = ImageStorageService.SaveResizedProductImage(pendingUploadedFilePath);
                    product.ImagePath = newlySavedImagePath;
                    oldImageToDelete = existingDatabaseImagePath;
                }
                else if (removeExistingImage)
                {
                    product.ImagePath = null;
                    oldImageToDelete = existingDatabaseImagePath;
                }
                else
                {
                    product.ImagePath = existingDatabaseImagePath;
                }

                if (editingProductId == null)
                {
                    int createdId = productRepository.InsertProduct(product);
                    MessageBox.Show(
                        $"Товар «{product.Name}» успешно добавлен (ID: {createdId}).",
                        "Информация",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
                else
                {
                    product.Id = editingProductId.Value;
                    productRepository.UpdateProduct(product);

                    if (!string.IsNullOrWhiteSpace(oldImageToDelete) && !string.Equals(oldImageToDelete, product.ImagePath, StringComparison.OrdinalIgnoreCase))
                    {
                        bool usedElsewhere = productRepository.IsImageReferencedByOtherProduct(oldImageToDelete, product.Id);
                        ImageStorageService.DeleteOldImageIfUnused(oldImageToDelete, usedElsewhere);
                    }

                    MessageBox.Show(
                        $"Изменения для товара «{product.Name}» успешно сохранены.",
                        "Информация",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }

                onSavedOrDeletedCallback.Invoke();
                Close();
            }
            catch (Exception ex)
            {
                if (!string.IsNullOrWhiteSpace(newlySavedImagePath))
                {
                    ImageStorageService.DeleteOldImageIfUnused(newlySavedImagePath, false);
                }

                DiagnosticsLogger.LogError("Ошибка сохранения товара в БД.", ex);
                MessageBox.Show(
                    $"Не удалось сохранить данные товара:\n{ex.Message}",
                    "Ошибка сохранения",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private bool TryValidateAndBuildProduct(out ProductItem product)
        {
            product = new ProductItem();
            List<string> errors = new List<string>();

            string article = ArticleTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(article))
            {
                errors.Add("• Заполните поле «Артикул».");
            }

            string name = NameTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                errors.Add("• Заполните поле «Наименование товара».");
            }

            if (CategoryComboBox.SelectedValue == null)
            {
                errors.Add("• Выберите категорию товара из выпадающего списка.");
            }

            if (ManufacturerComboBox.SelectedValue == null)
            {
                errors.Add("• Выберите производителя из выпадающего списка.");
            }

            string supplier = SupplierTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(supplier))
            {
                errors.Add("• Укажите поставщика товара.");
            }

            string unit = UnitTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(unit))
            {
                errors.Add("• Укажите единицу измерения (например: шт.).");
            }

            if (!TryParseFlexibleDecimal(PriceTextBox.Text, out decimal price) || price < 0m)
            {
                errors.Add("• Поле «Цена» должно содержать неотрицательное число (например: 740,50).");
            }
            else if (Math.Round(price, 2) != price)
            {
                errors.Add("• Поле «Цена» может содержать не более двух знаков после запятой (сотые доли).");
            }

            if (!int.TryParse(StockQuantityTextBox.Text.Trim(), out int stockQuantity) || stockQuantity < 0)
            {
                errors.Add("• Поле «Количество на складе» должно содержать целое неотрицательное число (0 или больше).");
            }

            if (!TryParseFlexibleDecimal(DiscountTextBox.Text, out decimal discount) || discount < 0m || discount > 100m)
            {
                errors.Add("• Поле «Действующая скидка» должно содержать число от 0 до 100.");
            }

            if (errors.Count > 0)
            {
                MessageBox.Show(
                    "Обнаружены ошибки при заполнении формы товара:\n\n"
                    + string.Join("\n", errors)
                    + "\n\nИсправьте указанные значения и повторите сохранение.",
                    "Ошибка ввода данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return false;
            }

            product.Article = article;
            product.Name = name;
            product.CategoryId = Convert.ToInt32(CategoryComboBox.SelectedValue);
            product.ManufacturerId = Convert.ToInt32(ManufacturerComboBox.SelectedValue);
            product.SupplierName = supplier;
            product.Price = Math.Round(price, 2, MidpointRounding.AwayFromZero);
            product.UnitName = unit;
            product.StockQuantity = stockQuantity;
            product.Discount = Math.Round(discount, 2, MidpointRounding.AwayFromZero);
            product.Description = DescriptionTextBox.Text.Trim();
            return true;
        }

        private static bool TryParseFlexibleDecimal(string input, out decimal value)
        {
            string normalized = input.Trim().Replace(',', '.');
            return decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
        }

        private void OnDeleteButtonClick(object sender, RoutedEventArgs e)
        {
            if (editingProductId == null)
            {
                return;
            }

            if (productRepository.IsProductInAnyOrder(editingProductId.Value))
            {
                MessageBox.Show(
                    "Невозможно удалить данный товар, так как он присутствует в оформленных заказах.\n\nСначала удалите этот товар из состава всех заказов.",
                    "Удаление запрещено",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return;
            }

            MessageBoxResult confirmation = MessageBox.Show(
                $"Вы действительно хотите удалить товар «{NameTextBox.Text.Trim()}»?\n\nОперация необратима.",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirmation != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                bool usedElsewhere = !string.IsNullOrWhiteSpace(existingDatabaseImagePath)
                    && productRepository.IsImageReferencedByOtherProduct(existingDatabaseImagePath, editingProductId.Value);

                productRepository.DeleteProduct(editingProductId.Value);
                ImageStorageService.DeleteOldImageIfUnused(existingDatabaseImagePath, usedElsewhere);

                onSavedOrDeletedCallback.Invoke();
                MessageBox.Show(
                    "Товар успешно удален из базы данных.",
                    "Информация",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                Close();
            }
            catch (Exception ex)
            {
                DiagnosticsLogger.LogError($"Ошибка удаления товара Id={editingProductId.Value}.", ex);
                MessageBox.Show(
                    $"Не удалось удалить товар:\n{ex.Message}",
                    "Ошибка удаления",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void OnBackButtonClick(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
