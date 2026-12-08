using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using VelosipedDrive.Models;
using VelosipedDrive.Services;

namespace VelosipedDrive.Views
{
    /// <summary>
    /// Окно просмотра списка заказов (для менеджера и администратора) и управления заказами (для администратора).
    /// </summary>
    public partial class OrdersWindow : Window
    {
        private readonly UserSession currentSession;
        private readonly CatalogWindow parentCatalogWindow;
        private readonly OrderRepository orderRepository = new OrderRepository();
        private OrderEditWindow? activeOrderEditWindow;
        private bool isReturningOrLoggingOut;

        /// <summary>
        /// Определяет видимость операций добавления, редактирования и удаления заказов.
        /// </summary>
        public Visibility AdminActionsVisibility => currentSession.IsAdmin ? Visibility.Visible : Visibility.Collapsed;

        /// <summary>
        /// Инициализирует окно списка заказов и загружает данные из БД.
        /// </summary>
        /// <param name="session">Текущая сессия пользователя.</param>
        /// <param name="catalogWindow">Родительское окно каталога товаров для обратного перехода.</param>
        public OrdersWindow(UserSession session, CatalogWindow catalogWindow)
        {
            currentSession = session;
            parentCatalogWindow = catalogWindow;
            DataContext = this;
            InitializeComponent();
            LoadBrandVisuals();
            ConfigureRoleAccess();
            ReloadOrders();
        }

        /// <summary>
        /// Повторно загружает список заказов из базы данных.
        /// </summary>
        public void ReloadOrders()
        {
            try
            {
                List<OrderRecord> orders = orderRepository.GetAllOrders();
                OrdersListBox.ItemsSource = orders;
                EmptyOrdersTextBlock.Visibility = orders.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
                OrdersCountTextBlock.Text = $"Всего заказов: {orders.Count}";
            }
            catch (Exception ex)
            {
                DiagnosticsLogger.LogError("Ошибка загрузки списка заказов.", ex);
                MessageBox.Show(
                    $"Не удалось загрузить заказы из базы данных:\n{ex.Message}",
                    "Ошибка загрузки данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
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
            AdminToolbar.Visibility = AdminActionsVisibility;
            AdminHintTextBlock.Visibility = AdminActionsVisibility;
        }

        private void OnAddOrderButtonClick(object sender, RoutedEventArgs e)
        {
            if (!currentSession.IsAdmin)
            {
                ShowAdminOnlyWarning();
                return;
            }

            OpenOrderEditWindow(null);
        }

        private void OnOrderCardMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (!currentSession.IsAdmin || IsClickInsideButton(e.OriginalSource as DependencyObject))
            {
                return;
            }

            if (sender is FrameworkElement element && element.DataContext is OrderRecord selectedOrder)
            {
                OpenOrderEditWindow(selectedOrder.Id);
            }
        }

        private void OnOrdersListBoxMouseDoubleClick(object sender, MouseButtonEventArgs e)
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

        private void OpenOrderEditWindow(int? orderId)
        {
            if (activeOrderEditWindow != null)
            {
                activeOrderEditWindow.Activate();
                MessageBox.Show(
                    "Окно добавления/редактирования заказа уже открыто.\n\nСохраните изменения или закройте текущее окно перед открытием другого заказа.",
                    "Предупреждение",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            activeOrderEditWindow = new OrderEditWindow(orderId, ReloadOrders);
            activeOrderEditWindow.Closed += OnOrderEditWindowClosed;
            activeOrderEditWindow.Show();
        }

        private void OnOrderEditWindowClosed(object? sender, EventArgs e)
        {
            activeOrderEditWindow = null;
        }

        private void OnDeleteOrderButtonClick(object sender, RoutedEventArgs e)
        {
            e.Handled = true;

            if (!currentSession.IsAdmin)
            {
                ShowAdminOnlyWarning();
                return;
            }

            if (sender is not Button deleteButton || deleteButton.Tag is not OrderRecord order)
            {
                return;
            }

            MessageBoxResult confirmation = MessageBox.Show(
                $"Вы действительно хотите удалить заказ № {order.Id} ({order.OrderArticleText})?\n\nДанная операция необратима.",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirmation != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                orderRepository.DeleteOrder(order.Id);
                ReloadOrders();
                MessageBox.Show(
                    $"Заказ № {order.Id} успешно удален.",
                    "Информация",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                DiagnosticsLogger.LogError($"Ошибка при удалении заказа Id={order.Id}.", ex);
                MessageBox.Show(
                    $"Не удалось удалить заказ:\n{ex.Message}",
                    "Ошибка удаления",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void OnBackButtonClick(object sender, RoutedEventArgs e)
        {
            isReturningOrLoggingOut = true;
            if (activeOrderEditWindow != null)
            {
                activeOrderEditWindow.Close();
            }

            parentCatalogWindow.ReloadProducts();
            parentCatalogWindow.Show();
            Close();
        }

        private void OnLogoutButtonClick(object sender, RoutedEventArgs e)
        {
            isReturningOrLoggingOut = true;
            if (activeOrderEditWindow != null)
            {
                activeOrderEditWindow.Close();
            }

            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            parentCatalogWindow.Close();
            Close();
        }

        private void OnWindowClosing(object? sender, CancelEventArgs e)
        {
            if (activeOrderEditWindow != null)
            {
                activeOrderEditWindow.Close();
            }

            if (!isReturningOrLoggingOut)
            {
                parentCatalogWindow.ReloadProducts();
                parentCatalogWindow.Show();
            }
        }

        private static void ShowAdminOnlyWarning()
        {
            MessageBox.Show(
                "Добавление, редактирование и удаление заказов доступны только пользователю с ролью «Администратор».",
                "Действие запрещено",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
    }
}
