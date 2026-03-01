using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace EmailValidatorLibrary
{
    /// <summary>
    /// Класс для валидации email адресов согласно RFC стандартам
    /// </summary>
    public class EmailValidator : IEmailValidator
    {
        // Допустимые символы в local-part (без кавычек)
        private static readonly HashSet<char> ValidLocalPartChars = new HashSet<char>(
            "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!#$%&'*+-/=?^_{|}~.".ToCharArray()
        );

        // Допустимые символы в доменных метках
        private static readonly HashSet<char> ValidDomainLabelChars = new HashSet<char>(
            "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789-".ToCharArray()
        );

        /// <summary>
        /// Проверяет, является ли строка корректным email адресом
        /// </summary>
        public bool IsValidEmail(string email)
        {
            return ValidateWithDetails(email).IsValid;
        }

        /// <summary>
        /// Проверяет email и возвращает подробную информацию о результате валидации
        /// </summary>
        public EmailValidationResult ValidateWithDetails(string email)
        {
            var result = new EmailValidationResult();

            if (string.IsNullOrWhiteSpace(email))
            {
                result.Errors.Add("Email не может быть пустым");
                return result;
            }

            // Удаляем пробелы в начале и конце
            email = email.Trim();

            // Проверка на наличие ровно одного символа @
            int atCount = email.Count(c => c == '@');
            if (atCount != 1)
            {
                if (atCount == 0)
                    result.Errors.Add("Отсутствует символ @");
                else
                    result.Errors.Add($"Найдено {atCount} символов @, должен быть ровно 1");
                return result;
            }

            // Разделение на local-part и domain-part
            string[] parts = email.Split('@');
            string localPart = parts[0];
            string domainPart = parts[1];

            result.LocalPart = localPart;
            result.DomainPart = domainPart;

            // Валидация local-part
            ValidateLocalPart(localPart, result);

            // Валидация domain-part
            ValidateDomainPart(domainPart, result);

            // Если есть ошибки, валидация не успешна
            result.IsValid = result.Errors.Count == 0;

            // Если email корректен, нормализуем его
            if (result.IsValid)
            {
                result.NormalizedEmail = NormalizeEmailInternal(localPart, domainPart);
            }

            return result;
        }

        /// <summary>
        /// Нормализует email адрес (приводит к нижнему регистру domain часть)
        /// </summary>
        public string NormalizeEmail(string email)
        {
            var result = ValidateWithDetails(email);
            return result.IsValid ? result.NormalizedEmail : null;
        }

        /// <summary>
        /// Внутренний метод нормализации
        /// </summary>
        private string NormalizeEmailInternal(string localPart, string domainPart)
        {
            // Domain-part приводится к нижнему регистру
            string normalizedDomain = domainPart.ToLowerInvariant();

            // Local-part обычно чувствителен к регистру, но многие почтовые системы игнорируют регистр
            // По стандарту local-part регистрозависим, но мы оставляем как есть
            return $"{localPart}@{normalizedDomain}";
        }

        /// <summary>
        /// Валидация local-part (часть до @)
        /// </summary>
        private void ValidateLocalPart(string localPart, EmailValidationResult result)
        {
            // Проверка длины
            if (localPart.Length < 1)
            {
                result.Errors.Add("Local-part не может быть пустым");
                return;
            }

            if (localPart.Length > 64)
            {
                result.Errors.Add($"Длина local-part превышает 64 символа (текущая: {localPart.Length})");
            }

            // Проверка на кавычки (quoted string)
            if (localPart.StartsWith("\"") && localPart.EndsWith("\""))
            {
                ValidateQuotedLocalPart(localPart, result);
                return;
            }

            // Обычный local-part
            ValidateRegularLocalPart(localPart, result);
        }

        /// <summary>
        /// Валидация обычного local-part (без кавычек)
        /// </summary>
        private void ValidateRegularLocalPart(string localPart, EmailValidationResult result)
        {
            // Проверка на пустые сегменты
            if (localPart.StartsWith("."))
            {
                result.Errors.Add("Local-part не может начинаться с точки");
            }

            if (localPart.EndsWith("."))
            {
                result.Errors.Add("Local-part не может заканчиваться точкой");
            }

            if (localPart.Contains(".."))
            {
                result.Errors.Add("Local-part не может содержать две точки подряд");
            }

            // Проверка допустимых символов
            for (int i = 0; i < localPart.Length; i++)
            {
                char c = localPart[i];
                if (!ValidLocalPartChars.Contains(c))
                {
                    result.Errors.Add($"Недопустимый символ '{c}' в local-part на позиции {i + 1}");
                }
            }
        }

        /// <summary>
        /// Валидация local-part в кавычках (для специальных случаев)
        /// </summary>
        private void ValidateQuotedLocalPart(string localPart, EmailValidationResult result)
        {
            // Удаляем кавычки
            string quotedContent = localPart.Substring(1, localPart.Length - 2);

            // Проверка длины содержимого
            if (quotedContent.Length > 62) // 64 - 2 кавычки
            {
                result.Errors.Add($"Длина quoted local-part превышает 62 символа (текущая: {quotedContent.Length})");
            }

            // В кавычках допускаются почти все символы, кроме некоторых управляющих
            // Упрощенная проверка
            for (int i = 0; i < quotedContent.Length; i++)
            {
                char c = quotedContent[i];
                if (c < 32 || c == 127) // Управляющие символы
                {
                    result.Errors.Add($"Недопустимый управляющий символ в quoted local-part на позиции {i + 1}");
                }
            }

            result.Warnings.Add("Использование кавычек в email может быть неподдерживаемо некоторыми почтовыми системами");
        }

        /// <summary>
        /// Валидация domain-part (часть после @)
        /// </summary>
        private void ValidateDomainPart(string domainPart, EmailValidationResult result)
        {
            // Проверка длины
            if (domainPart.Length < 1)
            {
                result.Errors.Add("Domain-part не может быть пустым");
                return;
            }

            if (domainPart.Length > 255)
            {
                result.Errors.Add($"Длина domain-part превышает 255 символов (текущая: {domainPart.Length})");
            }

            // Разделяем на метки по точкам
            string[] labels = domainPart.Split('.');

            // Проверка на пустые метки
            if (labels.Any(string.IsNullOrEmpty))
            {
                result.Errors.Add("Domain-part содержит пустые метки (две точки подряд или точка в начале/конце)");
            }

            // Проверка каждой метки
            for (int i = 0; i < labels.Length; i++)
            {
                string label = labels[i];
                bool isLastLabel = (i == labels.Length - 1);

                ValidateDomainLabel(label, isLastLabel, result);
            }

            // Проверка на минимальное количество меток
            if (labels.Length < 2)
            {
                result.Errors.Add("Domain-part должен содержать как минимум две метки (например: example.com)");
            }
        }

        /// <summary>
        /// Валидация отдельной доменной метки
        /// </summary>
        private void ValidateDomainLabel(string label, bool isLastLabel, EmailValidationResult result)
        {
            // Проверка длины метки
            if (label.Length < 1)
            {
                // Пустая метка уже обработана выше
                return;
            }

            if (label.Length > 63)
            {
                result.Errors.Add($"Длина метки '{label}' превышает 63 символа (текущая: {label.Length})");
            }

            // Проверка первого символа
            char firstChar = label[0];
            if (!IsLetterOrDigit(firstChar))
            {
                result.Errors.Add($"Метка '{label}' начинается с недопустимого символа '{firstChar}'. Должна начинаться с буквы или цифры");
            }

            // Проверка последнего символа
            char lastChar = label[label.Length - 1];
            if (!IsLetterOrDigit(lastChar))
            {
                result.Errors.Add($"Метка '{label}' заканчивается недопустимым символом '{lastChar}'. Должна заканчиваться буквой или цифрой");
            }

            // Проверка всех символов в метке
            for (int i = 0; i < label.Length; i++)
            {
                char c = label[i];
                if (!ValidDomainLabelChars.Contains(c))
                {
                    result.Errors.Add($"Недопустимый символ '{c}' в доменной метке '{label}' на позиции {i + 1}");
                }
            }

            // Специальная проверка для последней метки (TLD)
            if (isLastLabel)
            {
                // TLD должна содержать только буквы (по современным стандартам)
                if (!label.All(char.IsLetter))
                {
                    result.Errors.Add($"Последняя метка (TLD) '{label}' должна содержать только буквы");
                }

                // TLD должна быть минимум 2 символа
                if (label.Length < 2)
                {
                    result.Errors.Add($"Последняя метка (TLD) должна быть минимум 2 символа (текущая: {label.Length})");
                }
            }
        }

        /// <summary>
        /// Проверка, является ли символ буквой или цифрой
        /// </summary>
        private bool IsLetterOrDigit(char c)
        {
            return (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9');
        }
    }
}