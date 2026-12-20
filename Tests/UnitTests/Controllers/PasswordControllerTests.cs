using API_hm_3.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Service;

namespace UnitTests.Controllers
{
    public class PasswordControllerTests
    {
        private const string Password = "any-password";
        private const int ExpectedScore = 3;

        [Fact]
        public void Post_AnyPassword_ReturnsScoreFromService()
        {
            Mock<IPasswordService> passwordServiceMock = new();
            passwordServiceMock.Setup(service => service.CheckPasswordStrength(Password)).Returns(ExpectedScore);
            PasswordController controller = new(passwordServiceMock.Object);

            ActionResult<int> result = controller.Post(Password);

            Assert.Equal(ExpectedScore, result.Value);
            passwordServiceMock.Verify(service => service.CheckPasswordStrength(Password), Times.Once);
        }
    }
}
