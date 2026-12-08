using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using VelosipedDrive.Models;
using VelosipedDrive.Services;

namespace VelosipedDrive.Views
{
    /// <summary>
    /// Стартовое окно авторизации пользователей и входа в гостевом режиме.
    /// </summary>
    public partial class LoginWindow : Window
    {
        private readonly UserRepository userRepository = new UserRepository();

        /// <summary>
        /// Инициализирует окно входа, устанавливает иконку приложения и логотип компании.
        /// </summary>
        public LoginWindow()
        {
            InitializeComponent();
            LoadBrandVisuals();
            LoginTextBox.Focus();
        }

        private void LoadBrandVisuals()
        {
            string iconPath = ImageStorageService.GetResourceFilePath("icon.ico");
            if (File.Exists(iconPath))
            {
                Icon = BitmapFrame.Create(new Uri(iconPath, UriKind.Absolute));
            }

            LogoImage.Source = ImageStorageService.LoadAppImage("icon.png");
        }

        private void OnLoginButtonClick(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Поля «Логин» и «Пароль» обязательны для заполнения.\n\nВведите логин и пароль или нажмите «Войти как гость» для просмотра каталога без авторизации.",
                    "Предупреждение",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            try
            {
                UserSession? session = userRepository.Authenticate(login, password);
                if (session == null)
                {
                    MessageBox.Show(
                        "Неверный логин или пароль.\n\nПроверьте правильность ввода логина, регистр символов (Caps Lock) и раскладку клавиатуры, затем повторите попытку.",
                        "Ошибка авторизации",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                    PasswordBox.Clear();
                    PasswordBox.Focus();
                    return;
                }

                OpenCatalogWindow(session);
            }
            catch (Exception ex)
            {
                DiagnosticsLogger.LogError("Ошибка подключения к БД при авторизации.", ex);
                MessageBox.Show(
                    $"Не удалось выполнить вход из-за ошибки подключения к базе данных:\n{ex.Message}\n\nПроверьте, что служба Microsoft SQL Server запущена и база данных VelosipedDriveDB создана.",
                    "Ошибка базы данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void OnGuestButtonClick(object sender, RoutedEventArgs e)
        {
            DiagnosticsLogger.LogInformation("Выполнен вход в систему в роли гостя.");
            UserSession guestSession = UserSession.CreateGuest();
            OpenCatalogWindow(guestSession);
        }

        private void OpenCatalogWindow(UserSession session)
        {
            CatalogWindow catalogWindow = new CatalogWindow(session);
            catalogWindow.Show();
            Close();
        }
    }
}
