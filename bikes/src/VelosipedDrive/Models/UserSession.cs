namespace VelosipedDrive.Models
{
    /// <summary>
    /// Представляет текущую сессию пользователя или гостя в системе.
    /// </summary>
    public class UserSession
    {
        /// <summary>
        /// Идентификатор пользователя в базе данных (0 для гостя).
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Полное имя (ФИО) пользователя для отображения в интерфейсе.
        /// </summary>
        public string FullName { get; set; } = string.Empty;

        /// <summary>
        /// Логин учетной записи пользователя.
        /// </summary>
        public string Login { get; set; } = string.Empty;

        /// <summary>
        /// Наименование роли пользователя в системе.
        /// </summary>
        public string RoleName { get; set; } = string.Empty;

        /// <summary>
        /// Признак гостевого входа.
        /// </summary>
        public bool IsGuest => string.Equals(RoleName, "Гость", StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// Признак роли администратора с полным доступом к управлению товарами и заказами.
        /// </summary>
        public bool IsAdmin => string.Equals(RoleName, "Администратор", StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// Признак роли менеджера.
        /// </summary>
        public bool IsManager => string.Equals(RoleName, "Менеджер", StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// Определяет доступ к панели поиска, сортировки, фильтрации и просмотру заказов.
        /// </summary>
        public bool CanFilterSearchSortAndViewOrders => IsAdmin || IsManager;

        /// <summary>
        /// Создает гостевую сессию пользователя.
        /// </summary>
        /// <returns>Экземпляр гостевой сессии.</returns>
        public static UserSession CreateGuest()
        {
            return new UserSession
            {
                UserId = 0,
                FullName = "Гость",
                Login = string.Empty,
                RoleName = "Гость"
            };
        }
    }
}
