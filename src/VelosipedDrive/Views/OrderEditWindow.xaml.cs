using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using VelosipedDrive.Models;
using VelosipedDrive.Services;

namespace VelosipedDrive.Views
{
    /// <summary>
    /// Окно добавления нового или редактирования существующего заказа.
    /// </summary>
    public partial class OrderEditWindow : Window
    {
        private readonly int? editingOrderId;
        private readonly Action onSavedOrDeletedCallback;
        private readonly OrderRepository orderRepository = new OrderRepository();
        private readonly ProductRepository productRepository = new ProductRepository();
        private readonly UserRepository userRepository = new UserRepository();
        private List<ProductItem> availableProducts = new List<ProductItem>();

        /// <summary>
        /// Инициализирует окно в режиме добавления (orderId == null) или редактирования заказа.
        /// </summary>
        /// <param name="orderId">Идентификатор заказа или null для создания нового заказа.</param>
        /// <param name="onSavedOrDeleted">Обратный вызов для обновления списка заказов.</param>
        public OrderEditWindow(int? orderId, Action onSavedOrDeleted)
        {
            editingOrderId = orderId;
            onSavedOrDeletedCallback = onSavedOrDeleted;
            InitializeComponent();
            LoadWindowIcon();
            LoadLookups();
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

        private void LoadLookups()
        {
            StatusComboBox.ItemsSource = orderRepository.GetOrderStatuses();
            PickupPointComboBox.ItemsSource = orderRepository.GetPickupPoints();

            List<LookupItem> clientItems = new List<LookupItem>
            {
                new LookupItem
                {
                    Id = 0,
                    Name = "Не указан"
                }
            };
            clientItems.AddRange(userRepository.GetAllUsersForLookup());
            ClientComboBox.ItemsSource = clientItems;

            availableProducts = productRepository.GetAllProducts();
            QuickAddProductComboBox.ItemsSource = availableProducts
                .Select(product => new LookupItem
                {
                    Id = product.Id,
                    Name = $"{product.Article} — {product.Name}"
                })
                .ToList();
            QuickAddProductComboBox.DisplayMemberPath = "Name";
            if (QuickAddProductComboBox.Items.Count > 0)
            {
                QuickAddProductComboBox.SelectedIndex = 0;
            }
        }

        private void InitializeFormState()
        {
            if (editingOrderId == null)
            {
                Title = "ООО «ВелосипедДрайв» — Добавление заказа";
                HeaderTitleTextBlock.Text = "Добавление нового заказа";
                IdFieldPanel.Visibility = Visibility.Collapsed;
                DeleteButton.Visibility = Visibility.Collapsed;

                if (StatusComboBox.Items.Count > 0)
                {
                    StatusComboBox.SelectedIndex = 0;
                }

                if (PickupPointComboBox.Items.Count > 0)
                {
                    PickupPointComboBox.SelectedIndex = 0;
                }

                ClientComboBox.SelectedValue = 0;
                OrderDatePicker.SelectedDate = DateTime.Today;
                DeliveryDatePicker.SelectedDate = DateTime.Today.AddDays(3);
                PickupCodeTextBox.Text = orderRepository.GetNextPickupCode().ToString(CultureInfo.InvariantCulture);
                return;
            }

            Title = "ООО «ВелосипедДрайв» — Редактирование заказа";
            HeaderTitleTextBlock.Text = "Редактирование заказа";
            IdFieldPanel.Visibility = Visibility.Visible;
            DeleteButton.Visibility = Visibility.Visible;

            OrderRecord? order = orderRepository.GetOrderById(editingOrderId.Value);
            if (order == null)
            {
                MessageBox.Show(
                    "Выбранный заказ не найден в базе данных.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                Close();
                return;
            }

            OrderIdTextBox.Text = order.Id.ToString(CultureInfo.InvariantCulture);
            OrderArticlesTextBox.Text = order.OrderArticleText;
            StatusComboBox.SelectedValue = order.StatusId;
            PickupPointComboBox.SelectedValue = order.PickupPointId;
            OrderDatePicker.SelectedDate = order.OrderDate;
            DeliveryDatePicker.SelectedDate = order.DeliveryDate;
            ClientComboBox.SelectedValue = order.ClientId ?? 0;
            PickupCodeTextBox.Text = order.PickupCode.ToString(CultureInfo.InvariantCulture);
        }

        private void OnQuickAddItemButtonClick(object sender, RoutedEventArgs e)
        {
            if (QuickAddProductComboBox.SelectedItem is not LookupItem selectedLookup)
            {
                return;
            }

            ProductItem? product = availableProducts.FirstOrDefault(item => item.Id == selectedLookup.Id);
            if (product == null)
            {
                return;
            }

            if (!int.TryParse(QuickAddQuantityTextBox.Text.Trim(), out int quantity) || quantity <= 0)
            {
                MessageBox.Show(
                    "Количество добавляемой позиции должно быть целым числом больше нуля.",
                    "Ошибка ввода",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            string addition = $"{product.Article}, {quantity}";
            if (string.IsNullOrWhiteSpace(OrderArticlesTextBox.Text))
            {
                OrderArticlesTextBox.Text = addition;
            }
            else
            {
                OrderArticlesTextBox.Text = $"{OrderArticlesTextBox.Text.Trim().TrimEnd(',')}, {addition}";
            }
        }

        private void OnSaveButtonClick(object sender, RoutedEventArgs e)
        {
            if (!TryValidateAndBuildOrder(out OrderRecord order))
            {
                return;
            }

            try
            {
                if (editingOrderId == null)
                {
                    int newId = orderRepository.InsertOrder(order);
                    MessageBox.Show(
                        $"Заказ № {newId} успешно создан.",
                        "Информация",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
                else
                {
                    order.Id = editingOrderId.Value;
                    orderRepository.UpdateOrder(order);
                    MessageBox.Show(
                        $"Изменения заказа № {order.Id} успешно сохранены.",
                        "Информация",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }

                onSavedOrDeletedCallback.Invoke();
                Close();
            }
            catch (Exception ex)
            {
                DiagnosticsLogger.LogError("Ошибка сохранения заказа в БД.", ex);
                MessageBox.Show(
                    $"Не удалось сохранить заказ:\n{ex.Message}",
                    "Ошибка сохранения",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private bool TryValidateAndBuildOrder(out OrderRecord order)
        {
            order = new OrderRecord();
            List<string> errors = new List<string>();
            List<OrderItemEntry> parsedItems = new List<OrderItemEntry>();

            try
            {
                parsedItems = orderRepository.ParseAndValidateOrderArticles(OrderArticlesTextBox.Text);
            }
            catch (Exception ex)
            {
                errors.Add($"• {ex.Message}");
            }

            if (StatusComboBox.SelectedValue == null)
            {
                errors.Add("• Выберите статус заказа из выпадающего списка.");
            }

            if (PickupPointComboBox.SelectedValue == null)
            {
                errors.Add("• Выберите адрес пункта выдачи.");
            }

            if (OrderDatePicker.SelectedDate == null)
            {
                errors.Add("• Выберите дату заказа.");
            }

            if (DeliveryDatePicker.SelectedDate == null)
            {
                errors.Add("• Выберите дату выдачи (доставки).");
            }

            if (OrderDatePicker.SelectedDate != null && DeliveryDatePicker.SelectedDate != null
                && DeliveryDatePicker.SelectedDate.Value.Date < OrderDatePicker.SelectedDate.Value.Date)
            {
                errors.Add("• Дата выдачи (доставки) не может быть раньше даты оформления заказа.");
            }

            if (!int.TryParse(PickupCodeTextBox.Text.Trim(), out int pickupCode) || pickupCode <= 0)
            {
                errors.Add("• Код для получения должен быть положительным целым числом.");
            }

            if (errors.Count > 0)
            {
                MessageBox.Show(
                    "Обнаружены ошибки при заполнении формы заказа:\n\n"
                    + string.Join("\n", errors)
                    + "\n\nИсправьте указанные значения и повторите сохранение.",
                    "Ошибка ввода данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return false;
            }

            int selectedClientId = ClientComboBox.SelectedValue == null ? 0 : Convert.ToInt32(ClientComboBox.SelectedValue);
            order.Items = parsedItems;
            order.StatusId = Convert.ToInt32(StatusComboBox.SelectedValue);
            order.PickupPointId = Convert.ToInt32(PickupPointComboBox.SelectedValue);
            order.OrderDate = OrderDatePicker.SelectedDate!.Value.Date;
            order.DeliveryDate = DeliveryDatePicker.SelectedDate!.Value.Date;
            order.ClientId = selectedClientId > 0 ? selectedClientId : null;
            order.PickupCode = pickupCode;
            return true;
        }

        private void OnDeleteButtonClick(object sender, RoutedEventArgs e)
        {
            if (editingOrderId == null)
            {
                return;
            }

            MessageBoxResult confirmation = MessageBox.Show(
                $"Вы действительно хотите удалить заказ № {editingOrderId.Value}?\n\nДанная операция необратима.",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirmation != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                orderRepository.DeleteOrder(editingOrderId.Value);
                onSavedOrDeletedCallback.Invoke();
                MessageBox.Show(
                    $"Заказ № {editingOrderId.Value} успешно удален.",
                    "Информация",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                Close();
            }
            catch (Exception ex)
            {
                DiagnosticsLogger.LogError($"Ошибка удаления заказа Id={editingOrderId.Value}.", ex);
                MessageBox.Show(
                    $"Не удалось удалить заказ:\n{ex.Message}",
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
