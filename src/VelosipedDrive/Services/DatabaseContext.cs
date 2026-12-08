using System.Configuration;
using Microsoft.Data.SqlClient;

namespace VelosipedDrive.Services
{
    /// <summary>
    /// Предоставляет подключения к базе данных Microsoft SQL Server на основе конфигурации приложения.
    /// </summary>
    public static class DatabaseContext
    {
        private const string FallbackConnectionString =
            "Server=.;Database=VelosipedDriveDB;Trusted_Connection=True;TrustServerCertificate=True;";

        /// <summary>
        /// Возвращает строку подключения DefaultConnection из App.config или резервную строку подключения.
        /// </summary>
        public static string ConnectionString
        {
            get
            {
                ConnectionStringSettings? settings = ConfigurationManager.ConnectionStrings["DefaultConnection"];
                if (settings != null && !string.IsNullOrWhiteSpace(settings.ConnectionString))
                {
                    return settings.ConnectionString;
                }

                return FallbackConnectionString;
            }
        }

        /// <summary>
        /// Создает и открывает новое подключение SqlConnection.
        /// </summary>
        /// <returns>Открытое подключение к SQL Server.</returns>
        public static SqlConnection OpenConnection()
        {
            SqlConnection connection = new SqlConnection(ConnectionString);
            connection.Open();
            return connection;
        }
    }
}
