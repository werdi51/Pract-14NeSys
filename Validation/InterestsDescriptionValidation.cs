using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace pract12True.Validation
{
    public class InterestsDescriptionValidation : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString();

            if (string.IsNullOrEmpty(input))
            {
                return new ValidationResult(false, "Описание обязательно");
            }

            if (input.Length < 3)
            {
                return new ValidationResult(false, "Минимум 3 символов");
            }


            return ValidationResult.ValidResult;
        }
    }
}
