using Entities;
using Moq;
using Repository;
using Service;

namespace UnitTests.Services
{
    public class UserServiceTests
    {
        private const int UserId = 5;

        private readonly Mock<IUserRepository> _userRepositoryMock = new();
        private readonly UserService _userService;
        private readonly User _user = new() { UserId = UserId, Email = "dana@example.com", Password = "Str0ng!Passw0rd" };

        public UserServiceTests()
        {
            _userService = new UserService(_userRepositoryMock.Object);
        }

        [Fact]
        public async Task GetUserById_CallsRepositoryAndReturnsItsUser()
        {
            _userRepositoryMock.Setup(repository => repository.GetUserById(UserId)).ReturnsAsync(_user);

            User result = await _userService.GetUserById(UserId);

            Assert.Same(_user, result);
            _userRepositoryMock.Verify(repository => repository.GetUserById(UserId), Times.Once);
        }

        [Fact]
        public void AddUser_CallsRepositoryAndReturnsItsUser()
        {
            _userRepositoryMock.Setup(repository => repository.AddUser(_user)).Returns(_user);

            User result = _userService.AddUser(_user);

            Assert.Same(_user, result);
            _userRepositoryMock.Verify(repository => repository.AddUser(_user), Times.Once);
        }

        [Fact]
        public async Task Login_CallsRepositoryAndReturnsItsUser()
        {
            _userRepositoryMock.Setup(repository => repository.Login(_user)).ReturnsAsync(_user);

            User result = await _userService.Login(_user);

            Assert.Same(_user, result);
            _userRepositoryMock.Verify(repository => repository.Login(_user), Times.Once);
        }

        [Fact]
        public async Task UpdateUser_CallsRepositoryAndReturnsItsUser()
        {
            _userRepositoryMock.Setup(repository => repository.UpdateUser(_user)).ReturnsAsync(_user);

            User result = await _userService.UpdateUser(_user);

            Assert.Same(_user, result);
            _userRepositoryMock.Verify(repository => repository.UpdateUser(_user), Times.Once);
        }
    }
}
