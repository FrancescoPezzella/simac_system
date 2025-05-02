using Xunit;
using BusinessLogicLayer.Models;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace UnitTesting
{
    public class AddAccountModelTests
    {
        [Fact]
        public void ValidModel_ShouldPassValidation()
        {
            var model = new AddAccount
            {
                Username = "user",
                Email = "user@example.com",
                // MobilePhone will be tested once added to the model
                //MobilePhone = null,
                Password = "password123",
                ConfirmPassword = "password123"
                
            };

            var results = new List<ValidationResult>();
            var context = new ValidationContext(model, null, null);
            bool isValid = Validator.TryValidateObject(model, context, results, true);

            Assert.True(isValid);
        }

        [Fact]
        public void MismatchedPasswords_ShouldFailValidation()
        {
            var model = new AddAccount
            {
                Username = "user",
                Email = "user@example.com",
                //MobilePhone = null,
                Password = "password123",
                ConfirmPassword = "wrongpass"
            };

            var results = new List<ValidationResult>();
            var context = new ValidationContext(model, null, null);
            Validator.TryValidateObject(model, context, results, true);

            Assert.Contains(results, r => r.ErrorMessage == "Passwords do not match.");
        }
    }
}
