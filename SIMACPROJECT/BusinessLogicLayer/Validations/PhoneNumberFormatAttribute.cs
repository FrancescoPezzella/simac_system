using System.ComponentModel.DataAnnotations;

namespace BusinessLogicLayer.Validations
{
    public class PhoneNumberFormatAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (string.IsNullOrEmpty(value?.ToString()))
                return ValidationResult.Success;

            string number = value.ToString();
            // Basic regex: allows +, digits, spaces, hyphens, parentheses
            if (!System.Text.RegularExpressions.Regex.IsMatch(number, @"^\+?[\d\s\-\(\)]{7,25}$"))
                return new ValidationResult("Enter a valid number (e.g., +1234567890 or 123-456-7890).");

            // This attribute is way too strict, it only allows REAL phone number

            //var phoneNumberUtil = PhoneNumberUtil.GetInstance();

            //try
            //{
            //    var phoneNumber = phoneNumberUtil.Parse(value.ToString(), null);
            //    if (!phoneNumberUtil.IsValidNumber(phoneNumber))
            //    {
            //        return new ValidationResult(ErrorMessage ?? "Invalid phone number");
            //    }
            //}
            //catch (NumberParseException)
            //{
            //    return new ValidationResult(ErrorMessage ?? "Invalid phone number format");
            //}

            return ValidationResult.Success;
        }
    }
}
