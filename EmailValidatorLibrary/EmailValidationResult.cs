using System.Collections.Generic;

namespace EmailValidatorLibrary
{
    /// <summary>
    /// Класс, содержащий результат валидации email
    /// </summary>
    public class EmailValidationResult
    {
        /// <summary>
        /// Флаг успешной валидации
        /// </summary>
        public bool IsValid { get; set; }

        /// <summary>
        /// Нормализованный email (если валидация успешна)
        /// </summary>
        public string NormalizedEmail { get; set; }

        /// <summary>
        /// Local-part (часть до @)
        /// </summary>
        public string LocalPart { get; set; }

        /// <summary>
        /// Domain-part (часть после @)
        /// </summary>
        public string DomainPart { get; set; }

        /// <summary>
        /// Список ошибок валидации
        /// </summary>
        public List<string> Errors { get; set; } = new List<string>();

        /// <summary>
        /// Список предупреждений
        /// </summary>
        public List<string> Warnings { get; set; } = new List<string>();

        public EmailValidationResult()
        {
            IsValid = false;
        }

        public override string ToString()
        {
            if (IsValid)
            {
                return $"✓ Email корректен: {NormalizedEmail}";
            }
            else
            {
                return $"✗ Email некорректен: {string.Join("; ", Errors)}";
            }
        }
    }
}