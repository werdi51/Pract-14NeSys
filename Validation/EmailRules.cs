using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace pract12True.Validation
{
    public class EmailRules : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (string.IsNullOrEmpty(input))
            {
                return new ValidationResult(false, "Email обязателен");
            }

            if (!input.Contains("@"))
            {
                return new ValidationResult(false, "Email должен содержать @");
            }

            string[] parts = input.Split('@');

            if (parts.Length != 2)
            {
                return new ValidationResult(false, "Неправильный формат email");
            }

            string beforeAt = parts[0];
            string afterAt = parts[1];

            if (string.IsNullOrEmpty(beforeAt))
            {
                return new ValidationResult(false, "Нет имени пользователя в email");
            }

            if (!afterAt.Contains("."))
            {
                return new ValidationResult(false, "Email должен содержать точку после @");
            }

            string[] domainParts = afterAt.Split('.');

            if (domainParts.Length < 2)
            {
                return new ValidationResult(false, "Неправильный формат домена");
            }

            if (string.IsNullOrEmpty(domainParts[0]) || string.IsNullOrEmpty(domainParts[domainParts.Length - 1]))
            {
                return new ValidationResult(false, "Неправильный формат домена");
            }

            string inputLower = input.ToLower();

            foreach (string existingEmail in ValidationData.AllEmails)
            {
                string existingLower = existingEmail.ToLower();

                if (existingLower == inputLower)
                {
                    if (ValidationData.CurrentUserEmail != null &&
                        existingLower == ValidationData.CurrentUserEmail.ToLower())
                        continue;

                    return new ValidationResult(false, "Этот email уже используется");
                }
            }

            return ValidationResult.ValidResult;
        }
    }
}
