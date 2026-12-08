using System.Diagnostics;
using System.IO;

namespace VelosipedDrive.Services
{
    /// <summary>
    /// Сервис отладки и трассировки работы приложения на базе стандартных классов Debug, Trace и Stopwatch.
    /// </summary>
    public static class DiagnosticsLogger
    {
        private static TextWriterTraceListener? fileTraceListener;

        /// <summary>
        /// Инициализирует файловый прослушиватель трассировки в папке logs рядом с приложением.
        /// </summary>
        public static void Initialize()
        {
            if (fileTraceListener != null)
            {
                return;
            }

            string logsDirectory = Path.Combine(AppContext.BaseDirectory, "logs");
            Directory.CreateDirectory(logsDirectory);
            string logFilePath = Path.Combine(logsDirectory, "debug_trace.log");

            fileTraceListener = new TextWriterTraceListener(logFilePath, "FileTraceListener");
            Trace.Listeners.Add(fileTraceListener);
            Trace.AutoFlush = true;

            Debug.WriteLine("[DEBUG] Инициализирован прослушиватель отладки DiagnosticsLogger.");
            Trace.TraceInformation($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Сеанс трассировки открыт: {logFilePath}");
        }

        /// <summary>
        /// Записывает информационное сообщение в каналы Debug и Trace.
        /// </summary>
        /// <param name="message">Текст сообщения.</param>
        public static void LogInformation(string message)
        {
            string formatted = $"[{DateTime.Now:HH:mm:ss}] [INFO] {message}";
            Debug.WriteLine(formatted);
            Trace.TraceInformation(formatted);
        }

        /// <summary>
        /// Записывает предупреждение в каналы Debug и Trace.
        /// </summary>
        /// <param name="message">Текст предупреждения.</param>
        public static void LogWarning(string message)
        {
            string formatted = $"[{DateTime.Now:HH:mm:ss}] [WARN] {message}";
            Debug.WriteLine(formatted);
            Trace.TraceWarning(formatted);
        }

        /// <summary>
        /// Записывает сообщение об ошибке и подробности исключения в каналы Debug и Trace.
        /// </summary>
        /// <param name="message">Описание контекста ошибки.</param>
        /// <param name="exception">Необязательный объект исключения.</param>
        public static void LogError(string message, Exception? exception = null)
        {
            string details = exception == null ? message : $"{message} | {exception}";
            string formatted = $"[{DateTime.Now:HH:mm:ss}] [ERROR] {details}";
            Debug.WriteLine(formatted);
            Trace.TraceError(formatted);
        }

        /// <summary>
        /// Запускает секундомер для измерения времени выполнения операции.
        /// </summary>
        /// <returns>Запущенный экземпляр Stopwatch.</returns>
        public static Stopwatch StartOperationTimer()
        {
            return Stopwatch.StartNew();
        }

        /// <summary>
        /// Завершает измерение времени операции и фиксирует длительность в отладочном журнале.
        /// </summary>
        /// <param name="operationName">Наименование операции.</param>
        /// <param name="stopwatch">Экземпляр Stopwatch.</param>
        public static void StopOperationTimer(string operationName, Stopwatch stopwatch)
        {
            stopwatch.Stop();
            Debug.WriteLine($"[{DateTime.Now:HH:mm:ss}] [PERF] {operationName}: {stopwatch.ElapsedMilliseconds} мс");
            Trace.TraceInformation($"[{DateTime.Now:HH:mm:ss}] [PERF] {operationName}: {stopwatch.ElapsedMilliseconds} мс");
        }

        /// <summary>
        /// Сбрасывает буферы и освобождает файловый прослушиватель трассировки.
        /// </summary>
        public static void Shutdown()
        {
            if (fileTraceListener == null)
            {
                return;
            }

            Trace.Flush();
            Trace.Listeners.Remove(fileTraceListener);
            fileTraceListener.Dispose();
            fileTraceListener = null;
        }
    }
}
