namespace EmailValidatorLibrary
{
    /// <summary>
    /// Интерфейс для валидации email адресов
    /// </summary>
    public interface IEmailValidator
    {
        /// <summary>
        /// Проверяет, является ли строка корректным email адресом
        /// </summary>
        /// <param name="email">Email адрес для проверки</param>
        /// <returns>true если email корректен, иначе false</returns>
        bool IsValidEmail(string email);

        /// <summary>
        /// Проверяет email и возвращает подробную информацию о результате валидации
        /// </summary>
        /// <param name="email">Email адрес для проверки</param>
        /// <returns>Результат валидации с деталями</returns>
        EmailValidationResult ValidateWithDetails(string email);

        /// <summary>
        /// Нормализует email адрес (приводит к нижнему регистру domain часть)
        /// </summary>
        /// <param name="email">Email адрес для нормализации</param>
        /// <returns>Нормализованный email или null если email некорректен</returns>
        string NormalizeEmail(string email);
    }
}