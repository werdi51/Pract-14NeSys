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
    public class LoginRules : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (string.IsNullOrEmpty(input))
            {
                return new ValidationResult(false, "Логин обязателен");
            }

            if (input.Length < 5)
            {
                return new ValidationResult(false, "Минимум 5 символов");
            }

            foreach (char c in input)
            {
                bool isValid = char.IsLetterOrDigit(c) || c == '_';

                if (!isValid)
                {
                    return new ValidationResult(false, "Только буквы, цифры и подчеркивание");
                }
            }

            string inputLower = input.ToLower();

            foreach (string EstLogin in ValidationData.AllLogins)
            {
                string estLower = EstLogin.ToLower();

                if (estLower == inputLower)
                {
                    if (ValidationData.CurrentUserLogin != null &&
                        estLower == ValidationData.CurrentUserLogin.ToLower())
                        continue;

                    return new ValidationResult(false, "Этот логин уже используется");
                }
            }

            return ValidationResult.ValidResult;
        }
    }
}
