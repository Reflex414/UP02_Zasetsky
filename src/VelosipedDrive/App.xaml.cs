using System.Windows;
using System.Windows.Threading;
using VelosipedDrive.Services;

namespace VelosipedDrive
{
    /// <summary>
    /// Главный класс приложения ООО «ВелосипедДрайв».
    /// </summary>
    public partial class App : Application
    {
        /// <summary>
        /// Инициализирует систему отладочного логирования и перехват необработанных исключений при запуске приложения.
        /// </summary>
        /// <param name="e">Аргументы запуска приложения.</param>
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            DiagnosticsLogger.Initialize();
            DispatcherUnhandledException += OnApplicationDispatcherUnhandledException;
            DiagnosticsLogger.LogInformation("Приложение ООО «ВелосипедДрайв» успешно запущено.");
        }

        /// <summary>
        /// Освобождает ресурсы отладочного прослушивателя при завершении работы приложения.
        /// </summary>
        /// <param name="e">Аргументы завершения приложения.</param>
        protected override void OnExit(ExitEventArgs e)
        {
            DiagnosticsLogger.LogInformation("Завершение работы приложения.");
            DiagnosticsLogger.Shutdown();
            base.OnExit(e);
        }

        // Глобальный перехват исключений UI-потока предотвращает аварийное закрытие приложения.
        private void OnApplicationDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            DiagnosticsLogger.LogError("Необработанное исключение пользовательского интерфейса.", e.Exception);
            MessageBox.Show(
                $"Произошла непредвиденная ошибка:\n{e.Exception.Message}\n\nПроверьте подключение к базе данных и повторите действие.",
                "Ошибка приложения",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            e.Handled = true;
        }
    }
}
