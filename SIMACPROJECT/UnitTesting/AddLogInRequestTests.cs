using Xunit;
using BusinessLogicLayer.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace UnitTesting
{
    public class AddLogInRequestTests
    {
        private List<ValidationResult> ValidateModel(object model)
        {
            var results = new List<ValidationResult>();
            var context = new ValidationContext(model, null, null);
            Validator.TryValidateObject(model, context, results, true);
            return results;
        }

        [Fact]
        public void ValidModel_ShouldPass()
        {
            var model = new AddLogInRequest
            {
                Username = "user123",
                Password = "securepass"
            };

            var results = ValidateModel(model);
            Assert.Empty(results);
        }

        [Fact]
        public void MissingUsername_ShouldFail()
        {
            var model = new AddLogInRequest
            {
                Username = null,
                Password = "securepass"
            };

            var results = ValidateModel(model);
            Assert.Contains(results, r => r.ErrorMessage.Contains("Username is required"));
        }

        [Fact]
        public void MissingPassword_ShouldFail()
        {
            var model = new AddLogInRequest
            {
                Username = "user123",
                Password = null
            };

            var results = ValidateModel(model);
            Assert.Contains(results, r => r.ErrorMessage.Contains("Password is required"));
        }
    }
}
