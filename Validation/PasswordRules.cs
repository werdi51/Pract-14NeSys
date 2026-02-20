using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace pract12True.Validation
{
    class PasswordRules : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString();

            if (string.IsNullOrEmpty(input))
            {
                return new ValidationResult(false, "Пароль обязателен");
            }

            if (input.Length < 8)
            {
                return new ValidationResult(false, "Минимум 8 символов");
            }

            bool hasDigit = false;
            bool hasUpper = false;
            bool hasLower = false;
            bool hasSpecial = false;

            foreach (char c in input)
            {
                if (char.IsDigit(c)) hasDigit = true;
                if (char.IsUpper(c)) hasUpper = true;
                if (char.IsLower(c)) hasLower = true;
                if (!char.IsLetterOrDigit(c)) hasSpecial = true;
            }

            if (!hasDigit)
            {
                return new ValidationResult(false, "Нужна хотя бы одна цифра");
            }

            if (!hasUpper)
            {
                return new ValidationResult(false, "Нужна хотя бы одна заглавная буква");
            }

            if (!hasLower)
            {
                return new ValidationResult(false, "Нужна хотя бы одна строчная буква");
            }

            if (!hasSpecial)
            {
                return new ValidationResult(false, "Нужен хотя бы один специальный символ");
            }

            return ValidationResult.ValidResult;
        }
    }
}
