using API_hm_3.Controllers;
using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Service;

namespace UnitTests.Controllers
{
    public class UsersControllerTests
    {
        private const int ExistingUserId = 7;
        private const int MissingUserId = 999;
        private const string Email = "dana@example.com";
        private const string FirstName = "Dana";
        private const string LastName = "Levi";
        private const string Password = "Str0ng!Passw0rd";
        private const string WrongCredentialsMessage = "שם משתמש או סיסמא אינם נכונים";

        private readonly Mock<IUserService> _userServiceMock = new();
        private readonly UsersController _controller;

        public UsersControllerTests()
        {
            _controller = new UsersController(
                _userServiceMock.Object,
                Mock.Of<ILogger<UsersController>>(),
                TestMapperFactory.Create());
        }

        private static User CreateUser(int userId = ExistingUserId) => new()
        {
            UserId = userId,
            Email = Email,
            FirstName = FirstName,
            LastName = LastName,
            Password = Password
        };

        [Fact]
        public async Task Get_UserExists_ReturnsOkWithMappedUser()
        {
            _userServiceMock.Setup(service => service.GetUserById(ExistingUserId)).ReturnsAsync(CreateUser());

            ActionResult<UserDTOResponse> result = await _controller.Get(ExistingUserId);

            OkObjectResult okResult = Assert.IsType<OkObjectResult>(result.Result);
            UserDTOResponse user = Assert.IsType<UserDTOResponse>(okResult.Value);
            Assert.Equal(new UserDTOResponse(ExistingUserId, Email, FirstName, LastName), user);
        }

        [Fact]
        public async Task Get_UserDoesNotExist_ReturnsNotFound()
        {
            _userServiceMock.Setup(service => service.GetUserById(MissingUserId)).ReturnsAsync((User)null!);

            ActionResult<UserDTOResponse> result = await _controller.Get(MissingUserId);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public void Post_ValidUser_ReturnsCreatedAtGetWithNewUser()
        {
            UserDTORequest request = new(Email, FirstName, LastName, Password);
            _userServiceMock.Setup(service => service.AddUser(It.IsAny<User>()))
                .Returns((User user) => { user.UserId = ExistingUserId; return user; });

            ActionResult<UserDTOResponse> result = _controller.Post(request);

            CreatedAtActionResult createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(UsersController.Get), createdResult.ActionName);
            UserDTOResponse user = Assert.IsType<UserDTOResponse>(createdResult.Value);
            Assert.Equal(ExistingUserId, user.userId);
            Assert.Equal(Email, user.email);
        }

        [Fact]
        public void Post_ValidUser_PassesMappedUserToService()
        {
            UserDTORequest request = new(Email, FirstName, LastName, Password);
            _userServiceMock.Setup(service => service.AddUser(It.IsAny<User>())).Returns((User user) => user);

            _controller.Post(request);

            _userServiceMock.Verify(service => service.AddUser(It.Is<User>(user =>
                user.Email == Email && user.FirstName == FirstName &&
                user.LastName == LastName && user.Password == Password)), Times.Once);
        }

        [Fact]
        public async Task Login_ValidCredentials_ReturnsCreatedWithUser()
        {
            _userServiceMock.Setup(service => service.Login(It.IsAny<User>())).ReturnsAsync(CreateUser());

            ActionResult<UserDTOResponseLogin> result = await _controller.Login(new UserDTOLogin(Email, Password));

            CreatedAtActionResult createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            UserDTOResponseLogin user = Assert.IsType<UserDTOResponseLogin>(createdResult.Value);
            Assert.Equal(ExistingUserId, user.userId);
        }

        [Fact]
        public async Task Login_WrongCredentials_ReturnsNotFoundWithMessage()
        {
            _userServiceMock.Setup(service => service.Login(It.IsAny<User>())).ReturnsAsync((User)null!);

            ActionResult<UserDTOResponseLogin> result = await _controller.Login(new UserDTOLogin(Email, Password));

            NotFoundObjectResult notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
            Assert.Equal(WrongCredentialsMessage, notFoundResult.Value);
        }

        [Fact]
        public async Task Put_ExistingUser_UsesIdFromRouteAndReturnsOk()
        {
            UserDTORequest request = new(Email, FirstName, LastName, Password);
            _userServiceMock.Setup(service => service.UpdateUser(It.IsAny<User>())).ReturnsAsync((User user) => user);

            ActionResult<UserDTOResponse> result = await _controller.Put(ExistingUserId, request);

            _userServiceMock.Verify(service => service.UpdateUser(It.Is<User>(user => user.UserId == ExistingUserId)), Times.Once);
            OkObjectResult okResult = Assert.IsType<OkObjectResult>(result.Result);
            UserDTOResponse user = Assert.IsType<UserDTOResponse>(okResult.Value);
            Assert.Equal(ExistingUserId, user.userId);
        }

        [Fact]
        public async Task Put_UserDoesNotExist_ReturnsNotFound()
        {
            UserDTORequest request = new(Email, FirstName, LastName, Password);
            _userServiceMock.Setup(service => service.UpdateUser(It.IsAny<User>())).ReturnsAsync((User)null!);

            ActionResult<UserDTOResponse> result = await _controller.Put(MissingUserId, request);

            Assert.IsType<NotFoundResult>(result.Result);
        }
    }
}
