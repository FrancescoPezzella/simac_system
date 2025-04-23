using System.ComponentModel.DataAnnotations;
using PhoneNumbers;

namespace BusinessLogicLayer.Validations
{
    public class PhoneNumberFormatAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                return ValidationResult.Success;
            }

            var phoneNumberUtil = PhoneNumberUtil.GetInstance();

            try
            {
                var phoneNumber = phoneNumberUtil.Parse(value.ToString(), null);
                if (!phoneNumberUtil.IsValidNumber(phoneNumber))
                {
                    return new ValidationResult(ErrorMessage ?? "Invalid phone number");
                }
            }
            catch (NumberParseException)
            {
                return new ValidationResult(ErrorMessage ?? "Invalid phone number format");
            }

            return ValidationResult.Success;
        }
    }
}
