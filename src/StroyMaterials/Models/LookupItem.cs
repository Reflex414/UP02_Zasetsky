namespace StroyMaterials.Models
{
    /// <summary>
    /// Универсальный элемент справочника (идентификатор и отображаемое название).
    /// </summary>
    public class LookupItem
    {
        /// <summary>
        /// Первичный ключ записи справочника.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Наименование или текстовое представление элемента справочника.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Возвращает строковое представление элемента справочника.
        /// </summary>
        /// <returns>Наименование элемента.</returns>
        public override string ToString()
        {
            return Name;
        }
    }
}
