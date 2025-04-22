using Xunit;
using BusinessLogicLayer.Validations;

namespace UnitTesting
{
    public class EmailFormatAttributeTests
    {
        [Theory]
        [InlineData("test@example.com", true)]
        [InlineData("invalid-email", false)]
        [InlineData("test@.com", false)]
        [InlineData("test@com", false)]
        public void EmailFormatAttribute_ShouldValidateCorrectly(string email, bool expectedValid)
        {
            var attribute = new EmailFormatAttribute();
            var result = attribute.IsValid(email);

            Assert.Equal(expectedValid, result);
        }
    }
}
