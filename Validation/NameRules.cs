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
    public class NameRules : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (string.IsNullOrEmpty(input))
            {
                return new ValidationResult(false, "Имя обязательно");
            }

            if (input.Length < 2)
            {
                return new ValidationResult(false, "Минимум 2 символа");
            }

            foreach (char c in input)
            {
                bool isValid = char.IsLetter(c) || c == ' ';

                if (!isValid)
                {
                    return new ValidationResult(false, "Только буквы и пробелы");
                }
            }

            return ValidationResult.ValidResult;
        }
    }
}
