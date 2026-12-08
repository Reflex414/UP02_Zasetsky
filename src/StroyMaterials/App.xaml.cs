using System.Windows;
using System.Windows.Threading;
using StroyMaterials.Services;

namespace StroyMaterials
{
    /// <summary>
    /// Главный класс приложения ООО «СтройМатериалы».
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
            DiagnosticsLogger.LogInformation("Приложение ООО «СтройМатериалы» успешно запущено.");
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
