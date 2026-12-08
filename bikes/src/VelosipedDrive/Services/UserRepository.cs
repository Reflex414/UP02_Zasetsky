using System.Diagnostics;
using Microsoft.Data.SqlClient;
using VelosipedDrive.Models;

namespace VelosipedDrive.Services
{
    /// <summary>
    /// Выполняет операции аутентификации и выборки пользователей из базы данных.
    /// </summary>
    public class UserRepository
    {
        /// <summary>
        /// Проверяет логин и пароль пользователя в базе данных.
        /// </summary>
        /// <param name="login">Логин пользователя.</param>
        /// <param name="password">Пароль пользователя.</param>
        /// <returns>Объект сессии при успешной проверке или null при неверных данных.</returns>
        public UserSession? Authenticate(string login, string password)
        {
            Stopwatch timer = DiagnosticsLogger.StartOperationTimer();
            const string query = @"
                SELECT u.Id, u.FullName, u.Login, r.Name AS RoleName
                FROM dbo.Users u
                INNER JOIN dbo.Roles r ON u.RoleId = r.Id
                WHERE u.Login = @Login AND u.Password = @Password;";

            using (SqlConnection connection = DatabaseContext.OpenConnection())
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Login", login.Trim());
                    command.Parameters.AddWithValue("@Password", password);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            UserSession session = new UserSession
                            {
                                UserId = reader.GetInt32(0),
                                FullName = reader.GetString(1),
                                Login = reader.GetString(2),
                                RoleName = reader.GetString(3)
                            };
                            DiagnosticsLogger.StopOperationTimer($"Authenticate({login.Trim()})", timer);
                            DiagnosticsLogger.LogInformation($"Успешный вход пользователя: {session.FullName} ({session.RoleName}).");
                            return session;
                        }
                    }
                }
            }

            DiagnosticsLogger.StopOperationTimer($"AuthenticateFailed({login.Trim()})", timer);
            DiagnosticsLogger.LogWarning($"Неудачная попытка входа для логина: {login.Trim()}.");
            return null;
        }

        /// <summary>
        /// Загружает список пользователей для выбора клиента при оформлении заказа.
        /// </summary>
        /// <returns>Список элементов справочника пользователей.</returns>
        public List<LookupItem> GetAllUsersForLookup()
        {
            List<LookupItem> users = new List<LookupItem>();
            const string query = @"
                SELECT u.Id, u.FullName + N' (' + r.Name + N')' AS DisplayName
                FROM dbo.Users u
                INNER JOIN dbo.Roles r ON u.RoleId = r.Id
                ORDER BY u.FullName;";

            using (SqlConnection connection = DatabaseContext.OpenConnection())
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            users.Add(new LookupItem
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1)
                            });
                        }
                    }
                }
            }

            return users;
        }
    }
}
