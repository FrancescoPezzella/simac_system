using SIMACPROJECT.ModelsHere.ViewModels;

namespace SimacProject.UnitTesting
{
    [TestClass]
    public sealed class SignUpModelTests
    {
        [TestMethod]
        public void PasswordsMatch_WhenPasswordsAreSame_ReturnsTrue()
        {
            // Arrange
            var signUpModel = new SignUpModel(null)
            {
                AddNewUserRequest = new AddAppUser
                {
                    Password = "test123",
                    ConfirmPassword = "test123"
                }
            };

            // Act
            bool result = signUpModel.PasswordsMatch();

            // Assert
            Assert.IsTrue(result, "Passwords should match when they are the same");
        }
    }
}
