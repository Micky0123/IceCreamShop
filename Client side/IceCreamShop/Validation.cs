using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace IceCreamShop
{
    public class ValidationPhone : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (Legal.IsCellPhone(value.ToString()))
                return ValidationResult.ValidResult;
            return new ValidationResult(false, "ערך לא תקין");
        }
    }

    public class ValidationHebrow : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (Legal.IsHebrew(value.ToString()))
                return ValidationResult.ValidResult;
            return new ValidationResult(false, "ערך לא תקין");
        }
    }
    public class ValidationId : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (value is string)
                if (Legal.LegalId(value.ToString()))
                    return ValidationResult.ValidResult;
            return new ValidationResult(false, "ערך לא תואם");

        }
    }

}
