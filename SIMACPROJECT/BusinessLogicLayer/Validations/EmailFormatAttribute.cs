using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace BusinessLogicLayer.Validations
{
    public class EmailFormatAttribute : ValidationAttribute
    {
        // More comprehensive email regex pattern
        private const string EmailPattern =
            @"^(?!\.)(?!.*\.\.)(?!.*@\.)(?!.*\.@)(?!.*\.$)[a-zA-Z0-9!#$%&'*+\-/=?^_`{|}~]+(\.[a-zA-Z0-9!#$%&'*+\-/=?^_`{|}~]+)*@([a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?\.)+[a-zA-Z]{2,}$";

        public EmailFormatAttribute()
        {
            ErrorMessage = "The email address is not valid.";
        }

        public override bool IsValid(object value)
        {
            if (value == null)
            {
                return true; // Let RequiredAttribute handle null checks
            }

            if (!(value is string email))
            {
                return false;
            }

            // Trim and check for whitespace
            if (email != email.Trim() || email.Contains(" "))
            {
                ErrorMessage = "Email cannot contain leading, trailing, or internal spaces.";
                return false;
            }

            // Check for basic structure first (more efficient than regex)
            int atIndex = email.IndexOf('@');
            if (atIndex <= 0 || atIndex == email.Length - 1 || atIndex != email.LastIndexOf('@'))
            {
                ErrorMessage = "Email must contain exactly one @ symbol between valid local and domain parts.";
                return false;
            }

            // Full regex validation
            if (!Regex.IsMatch(email, EmailPattern))
            {
                ErrorMessage = "Email format is invalid. Please use a standard email format (e.g., user@example.com).";
                return false;
            }

            return true;
        }
    }
}
