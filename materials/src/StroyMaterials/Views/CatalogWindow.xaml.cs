using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using StroyMaterials.Models;
using StroyMaterials.Services;

namespace StroyMaterials.Views
{
    /// <summary>
    /// Главное рабочее окно отображения каталога строительных материалов, поиска, фильтрации по производителю, сортировки и переходов к управлению.
    /// </summary>
    public partial class CatalogWindow : Window
    {
        private readonly UserSession currentSession;
        private readonly ProductRepository productRepository = new ProductRepository();
        private List<ProductItem> allProducts = new List<ProductItem>();
        private ProductEditWindow? activeProductEditWindow;
        private bool isLoggingOut;

        /// <summary>
        /// Определяет видимость элементов управления, доступных только администратору.
        /// </summary>
        public Visibility AdminActionsVisibility => currentSession.IsAdmin ? Visibility.Visible : Visibility.Collapsed;

        /// <summary>
        /// Инициализирует окно каталога товаров для текущей пользовательской сессии.
        /// </summary>
        /// <param name="session">Данные авторизованного пользователя или гостя.</param>
        public CatalogWindow(UserSession session)
        {
            currentSession = session;
            DataContext = this;
            InitializeComponent();
            LoadBrandVisuals();
            ConfigureRoleAccess();
            InitializeSortAndFilterOptions();
            LoadProductsFromDatabase();
        }

        /// <summary>
        /// Повторно загружает список товаров, справочник производителей и применяет текущие параметры отбора.
        /// </summary>
        public void ReloadProducts()
        {
            RefreshManufacturerFilterItems();
            LoadProductsFromDatabase();
        }

        private void LoadBrandVisuals()
        {
            string iconPath = ImageStorageService.GetResourceFilePath("icon.ico");
            if (File.Exists(iconPath))
            {
                Icon = BitmapFrame.Create(new Uri(iconPath, UriKind.Absolute));
            }

            HeaderLogoImage.Source = ImageStorageService.LoadAppImage("icon.png");
        }

        private void ConfigureRoleAccess()
        {
            UserFullNameTextBlock.Text = currentSession.FullName;
            UserRoleTextBlock.Text = currentSession.RoleName;

            bool showTools = currentSession.CanFilterSearchSortAndViewOrders;
            ToolsPanel.Visibility = showTools ? Visibility.Visible : Visibility.Collapsed;
            OrdersButton.Visibility = showTools ? Visibility.Visible : Visibility.Collapsed;

            AddProductButton.Visibility = AdminActionsVisibility;
            AdminHintTextBlock.Visibility = AdminActionsVisibility;
        }

        private void InitializeSortAndFilterOptions()
        {
            SortComboBox.ItemsSource = new List<string>
            {
                "Без сортировки",
                "Количество на складе (по возрастанию)",
                "Количество на складе (по убыванию)",
                "Цена (по возрастанию)",
                "Цена (по убыванию)",
                "Действующая скидка (по возрастанию)",
                "Действующая скидка (по убыванию)"
            };
            SortComboBox.SelectedIndex = 0;

            RefreshManufacturerFilterItems();
        }

        private void RefreshManufacturerFilterItems()
        {
            int previousSelection = ManufacturerFilterComboBox.SelectedValue is int selectedId ? selectedId : 0;
            List<LookupItem> items = new List<LookupItem>
            {
                new LookupItem
                {
                    Id = 0,
                    Name = "Все производители"
                }
            };
            items.AddRange(productRepository.GetManufacturers());

            ManufacturerFilterComboBox.ItemsSource = items;
            ManufacturerFilterComboBox.SelectedValue = items.Any(item => item.Id == previousSelection) ? previousSelection : 0;
        }

        private void LoadProductsFromDatabase()
        {
            try
            {
                allProducts = productRepository.GetAllProducts();
                ApplyProductQuery();
            }
            catch (Exception ex)
            {
                DiagnosticsLogger.LogError("Ошибка загрузки каталога товаров из базы данных.", ex);
                MessageBox.Show(
                    $"Не удалось загрузить список товаров из базы данных:\n{ex.Message}",
                    "Ошибка загрузки данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void ApplyProductQuery()
        {
            if (allProducts == null || ProductsListBox == null)
            {
                return;
            }

            IEnumerable<ProductItem> query = allProducts;

            if (currentSession.CanFilterSearchSortAndViewOrders)
            {
                query = ApplyManufacturerFilter(query);
                query = ApplySearchFilter(query);
                query = ApplySorting(query);
            }

            List<ProductItem> filteredProducts = query.ToList();
            ProductsListBox.ItemsSource = filteredProducts;
            EmptyResultsTextBlock.Visibility = filteredProducts.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            StatusCountTextBlock.Text = $"Отображено товаров: {filteredProducts.Count} из {allProducts.Count}";
        }

        private IEnumerable<ProductItem> ApplyManufacturerFilter(IEnumerable<ProductItem> source)
        {
            if (ManufacturerFilterComboBox.SelectedValue is int manufacturerId && manufacturerId > 0)
            {
                return source.Where(product => product.ManufacturerId == manufacturerId);
            }

            return source;
        }

        // Разбиение запроса на слова позволяет искать сразу по нескольким текстовым атрибутам товара.
        private IEnumerable<ProductItem> ApplySearchFilter(IEnumerable<ProductItem> source)
        {
            string rawSearch = SearchTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(rawSearch))
            {
                return source;
            }

            string[] tokens = rawSearch.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            return source.Where(product => tokens.All(token => ProductMatchesToken(product, token)));
        }

        private static bool ProductMatchesToken(ProductItem product, string token)
        {
            return product.Name.Contains(token, StringComparison.OrdinalIgnoreCase)
                || product.CategoryName.Contains(token, StringComparison.OrdinalIgnoreCase)
                || product.Description.Contains(token, StringComparison.OrdinalIgnoreCase)
                || product.ManufacturerName.Contains(token, StringComparison.OrdinalIgnoreCase)
                || product.SupplierName.Contains(token, StringComparison.OrdinalIgnoreCase)
                || product.UnitName.Contains(token, StringComparison.OrdinalIgnoreCase)
                || product.Article.Contains(token, StringComparison.OrdinalIgnoreCase);
        }

        private IEnumerable<ProductItem> ApplySorting(IEnumerable<ProductItem> source)
        {
            return SortComboBox.SelectedIndex switch
            {
                1 => source.OrderBy(product => product.StockQuantity),
                2 => source.OrderByDescending(product => product.StockQuantity),
                3 => source.OrderBy(product => product.Price),
                4 => source.OrderByDescending(product => product.Price),
                5 => source.OrderBy(product => product.Discount),
                6 => source.OrderByDescending(product => product.Discount),
                _ => source.OrderBy(product => product.Id)
            };
        }

        private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyProductQuery();
        }

        private void OnSortSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyProductQuery();
        }

        private void OnFilterSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyProductQuery();
        }

        private void OnAddProductButtonClick(object sender, RoutedEventArgs e)
        {
            if (!currentSession.IsAdmin)
            {
                ShowAdminOnlyWarning();
                return;
            }

            OpenProductEditWindow(null);
        }

        private void OnProductCardMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (!currentSession.IsAdmin || IsClickInsideButton(e.OriginalSource as DependencyObject))
            {
                return;
            }

            if (sender is FrameworkElement element && element.DataContext is ProductItem selectedProduct)
            {
                OpenProductEditWindow(selectedProduct.Id);
            }
        }

        private void OnProductsListBoxMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (!currentSession.IsAdmin)
            {
                ShowAdminOnlyWarning();
            }
        }

        private static bool IsClickInsideButton(DependencyObject? source)
        {
            DependencyObject? current = source;
            while (current != null)
            {
                if (current is Button)
                {
                    return true;
                }

                current = VisualTreeHelper.GetParent(current);
            }

            return false;
        }

        // Гарантирует открытие не более одного окна добавления/редактирования товара одновременно.
        private void OpenProductEditWindow(int? productId)
        {
            if (activeProductEditWindow != null)
            {
                activeProductEditWindow.Activate();
                MessageBox.Show(
                    "Окно добавления/редактирования товара уже открыто.\n\nСохраните изменения или закройте текущее окно перед открытием другого товара.",
                    "Предупреждение",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            activeProductEditWindow = new ProductEditWindow(productId, ReloadProducts);
            activeProductEditWindow.Closed += OnProductEditWindowClosed;
            activeProductEditWindow.Show();
        }

        private void OnProductEditWindowClosed(object? sender, EventArgs e)
        {
            activeProductEditWindow = null;
        }

        private void OnDeleteProductButtonClick(object sender, RoutedEventArgs e)
        {
            e.Handled = true;

            if (!currentSession.IsAdmin)
            {
                ShowAdminOnlyWarning();
                return;
            }

            if (sender is not Button deleteButton || deleteButton.Tag is not ProductItem product)
            {
                return;
            }

            if (productRepository.IsProductInAnyOrder(product.Id))
            {
                MessageBox.Show(
                    $"Товар «{product.Name}» ({product.Article}) невозможно удалить, так как он присутствует в одном или нескольких заказах.\n\nДля удаления товара сначала исключите его из всех связанных заказов.",
                    "Удаление запрещено",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return;
            }

            MessageBoxResult confirmation = MessageBox.Show(
                $"Вы действительно хотите удалить товар «{product.Name}» (артикул {product.Article})?\n\nДанная операция необратима.",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirmation != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                bool imageReferencedElsewhere = !string.IsNullOrWhiteSpace(product.ImagePath)
                    && productRepository.IsImageReferencedByOtherProduct(product.ImagePath, product.Id);

                productRepository.DeleteProduct(product.Id);
                ImageStorageService.DeleteOldImageIfUnused(product.ImagePath, imageReferencedElsewhere);
                ReloadProducts();

                MessageBox.Show(
                    $"Товар «{product.Name}» успешно удален из базы данных.",
                    "Информация",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                DiagnosticsLogger.LogError($"Ошибка при удалении товара Id={product.Id}.", ex);
                MessageBox.Show(
                    $"Не удалось удалить товар:\n{ex.Message}",
                    "Ошибка удаления",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void OnOrdersButtonClick(object sender, RoutedEventArgs e)
        {
            if (!currentSession.CanFilterSearchSortAndViewOrders)
            {
                MessageBox.Show(
                    "Просмотр заказов доступен только Менеджеру и Администратору.",
                    "Доступ ограничен",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (activeProductEditWindow != null)
            {
                activeProductEditWindow.Close();
            }

            OrdersWindow ordersWindow = new OrdersWindow(currentSession, this);
            ordersWindow.Show();
            Hide();
        }

        private void OnLogoutButtonClick(object sender, RoutedEventArgs e)
        {
            isLoggingOut = true;
            if (activeProductEditWindow != null)
            {
                activeProductEditWindow.Close();
            }

            DiagnosticsLogger.LogInformation($"Выход пользователя {currentSession.FullName} на экран авторизации.");
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            Close();
        }

        private void OnWindowClosing(object? sender, CancelEventArgs e)
        {
            if (!isLoggingOut && activeProductEditWindow != null)
            {
                activeProductEditWindow.Close();
            }
        }

        private static void ShowAdminOnlyWarning()
        {
            MessageBox.Show(
                "Добавление, редактирование и удаление товаров разрешены только пользователю с ролью «Администратор».",
                "Действие запрещено",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
    }
}
